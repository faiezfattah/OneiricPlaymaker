using Yarn.Unity;
using System.Threading;
using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.Pool;
using VContainer;
using System.Collections.Generic;
using Oneiric.TheaterModule;

#nullable enable

namespace Oneiric.Yarnball {
    public struct TransitionInfo {
        public string? Transition;
        public string? Background;
        public float Duration;
        public string? Layout;
    }
    public class YarnballRunner : DialoguePresenterBase {
        public DialogueRunner dialogueRunner;

        CancellationTokenSource? _transitionCTS;
        UniTaskCompletionSource? _transitionCompletionSource;
        public List<DialoguePresenterBase> DialoguePresenters = new();
        public List<DialogueBox> DialogueBoxes = new(); // new api use this in favor of DialoguePresenterBase later
        public Layout CurrentLayout;
        [Inject] BackgroundManager _bg;
        [Inject] InterludeManager _interlude;
        [Inject] LayoutManager _layout;
        // Conceptual flow for a headless UI evaluator
        public override async YarnTask OnDialogueStartedAsync(CancellationToken token = default) {
            if (_transitionCompletionSource != null) await _transitionCompletionSource.Task;

            using (ListPool<YarnTask>.Get(out var tasks)) {
                foreach (var presenter in DialoguePresenters)
                    tasks.Add(presenter.OnDialogueStartedAsync(token));

                await YarnTask.WhenAll(tasks);
            }
        }

        public override async YarnTask OnDialogueCompleteAsync(CancellationToken token = default) {
            using (ListPool<YarnTask>.Get(out var tasks)) {
                foreach (var presenter in DialoguePresenters)
                    tasks.Add(presenter.OnDialogueCompleteAsync(token));

                await YarnTask.WhenAll(tasks);
            }
        }

        public override async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token) {
            if (_transitionCompletionSource != null) await _transitionCompletionSource.Task;
            int boxId = -1;

            // TODO: metadata flexible parsing
            foreach (var s in line.Metadata) {
                var split = s.Split(':');
                string left = split[0];                             // guarantee?
                string? right = split.Length > 1 ? split[1] : null; // not guaranteed

                Debug.Log(left + ": " + right);
                

                switch (left) {
                    case "box":
                        boxId = int.Parse(right);
                        // await PresentBox(value, line, token);
                        break;
                }
            }
            await CurrentLayout.RunLineAsync(line, token, boxId);

            using (ListPool<YarnTask>.Get(out var tasks)) {
                foreach (var presenter in DialoguePresenters)
                    tasks.Add(presenter.RunLineAsync(line, token));

                await YarnTask.WhenAll(tasks);
            }
        }
        // TODO: move to FixedLayout.cs
        async UniTask PresentBox(int value, LocalizedLine line, LineCancellationToken token)
        {
            foreach (var presenter in DialogueBoxes) {
                if (!presenter.TryGetComponent<DialogueBox>(out var box) || box.Id != value) {
                    continue;
                }

                Debug.Log($"Presenting box {value}");
                await box.SetText(line, token.HurryUpToken);
                return;
            }
        }

        public override async YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken) {
            if (_transitionCompletionSource != null) await _transitionCompletionSource.Task;

            var pick = await CurrentLayout.RunOptionsAsync(dialogueOptions, cancellationToken, 0);
            
            return pick;
        }
        private static async UniTask AwaitOption(YarnTask<DialogueOption?> task, UniTaskCompletionSource<DialogueOption?> completionSource) {
            try {
                completionSource.TrySetResult(await task);
            } catch (Exception exception) {
                completionSource.TrySetException(exception);
            }
        }

        public override async YarnTask OnNodeEnter(string nodeName, CancellationToken token = default(CancellationToken)) {
            foreach (var presenter in DialoguePresenters)
                presenter.OnNodeEnter(nodeName, token).Forget();        // TODO: make them async....?

            var transition = dialogueRunner.Dialogue.GetHeaderValue(nodeName, "transition");
            var background = dialogueRunner.Dialogue.GetHeaderValue(nodeName, "background");
            var duration = dialogueRunner.Dialogue.GetHeaderValue(nodeName, "duration");
            var layout = dialogueRunner.Dialogue.GetHeaderValue(nodeName, "layout");

            if (string.IsNullOrEmpty(background)) return;       // no need to transition if no background is specified


            var transitionInfo = new TransitionInfo {
                Transition = transition,
                Background = background,
                Duration = duration != null ? float.Parse(duration) : 0.5f,
                Layout = layout,
            };

            await RunTransition(transitionInfo);
        }

        public async UniTask RunTransition(TransitionInfo transitionInfo) {
            if (_transitionCompletionSource != null) {
                _transitionCompletionSource.TrySetCanceled();
            }
            if (_transitionCTS != null) {
                _transitionCTS.Cancel();
            }

            _transitionCTS = new();
            _transitionCompletionSource = new();

            // run transition
            if (transitionInfo.Transition != null) {
                await _interlude.Begin(transitionInfo.Transition);    // TODO: make interlude accept duration
            }

            var tasks = new UniTask[2];
            if (transitionInfo.Background != null) {
                tasks[0] = _bg.SetBackground(transitionInfo.Background);
            }
            if (transitionInfo.Layout != null) {
                tasks[1] = _layout.SetLayout(transitionInfo.Layout);
            }
            await UniTask.WhenAll(tasks);            

            await _interlude.End();
            
            await UniTask.NextFrame();
            Debug.Log($"Running transition: {transitionInfo.Transition} for {transitionInfo.Background}");

            _transitionCompletionSource.TrySetResult();
            _transitionCompletionSource = null;
        }

        public override YarnTask OnNodeExit(string nodeName, CancellationToken token = default(CancellationToken)) {
            foreach (var presenter in DialoguePresenters)
                presenter.OnNodeExit(nodeName);

            return YarnTask.CompletedTask;
        }
    }
}
