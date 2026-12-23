using Yarn.Unity;
using System.Threading;
using Cysharp.Threading.Tasks;
using System;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Pool;
using VContainer;
using Alchemy.Inspector;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using Oneiric.TheaterModule;

#nullable enable

namespace Oneiric.Yarnball {
    public struct TransitionInfo {
        public TransitionType? TransitionType;
        public string? Background;
        public float Duration;
        public string? Layout;
    }
    public enum TransitionType {
        Immediate,
        Dissolve,
        CrossFade,
    }
    public class YarnballRunner : DialoguePresenterBase {
        public DialogueRunner dialogueRunner;

        CancellationTokenSource? _transitionCTS;
        UniTaskCompletionSource? _transitionCompletionSource;
        public List<DialoguePresenterBase> DialoguePresenters = new();
        public List<DialogueBox> DialogueBoxes = new(); // new api use this in favor of DialoguePresenterBase later
        [Inject] BackgroundManager _bg;
        // Conceptual flow for a headless UI evaluator
        public override async YarnTask OnDialogueStartedAsync() {
            if (_transitionCompletionSource != null) await _transitionCompletionSource.Task;

            using (ListPool<YarnTask>.Get(out var tasks)) {
                foreach (var presenter in DialoguePresenters)
                    tasks.Add(presenter.OnDialogueStartedAsync());

                await YarnTask.WhenAll(tasks);
            }
        }

        public override async YarnTask OnDialogueCompleteAsync() {
            using (ListPool<YarnTask>.Get(out var tasks)) {
                foreach (var presenter in DialoguePresenters)
                    tasks.Add(presenter.OnDialogueCompleteAsync());

                await YarnTask.WhenAll(tasks);
            }
        }

        public override async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token) {
            if (_transitionCompletionSource != null) await _transitionCompletionSource.Task;

            foreach (var s in line.Metadata) {
                var split = s.Split(':');
                string left = split[0];                             // guarantee?
                string? right = split.Length > 1 ? split[1] : null; // not guaranteed

                Debug.Log(left + ": " + right);

                switch (left) {
                    case "box":
                        int value = int.Parse(right);
                        await PresentBox(value, line, token);
                        break;
                }
            }

            using (ListPool<YarnTask>.Get(out var tasks)) {
                foreach (var presenter in DialoguePresenters)
                    tasks.Add(presenter.RunLineAsync(line, token));

                await YarnTask.WhenAll(tasks);
            }
        }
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

            using (ListPool<YarnTask<DialogueOption?>>.Get(out var tasks)) {

                foreach (var presenter in DialoguePresenters)
                    tasks.Add(presenter.RunOptionsAsync(dialogueOptions, cancellationToken));

                if (tasks.Count == 0) return null;

                var completionSource = new UniTaskCompletionSource<DialogueOption?>();
                foreach (var task in tasks)
                    AwaitOption(task, completionSource).Forget();

                return await completionSource.Task;
            }
        }
        private static async UniTask AwaitOption(YarnTask<DialogueOption?> task, UniTaskCompletionSource<DialogueOption?> completionSource) {
            try {
                completionSource.TrySetResult(await task);
            } catch (Exception exception) {
                completionSource.TrySetException(exception);
            }
        }

        public override void OnNodeEnter(string nodeName) {
            foreach (var presenter in DialoguePresenters)
                presenter.OnNodeEnter(nodeName);

            var transitionType = dialogueRunner.Dialogue.GetHeaderValue(nodeName, "transition");
            var background = dialogueRunner.Dialogue.GetHeaderValue(nodeName, "background");
            var duration = dialogueRunner.Dialogue.GetHeaderValue(nodeName, "duration");
            var layout = dialogueRunner.Dialogue.GetHeaderValue(nodeName, "layout");

            if (string.IsNullOrEmpty(background)) return;       // no need to transition if no background is specified

            var transitionTypeEnum = Enum.TryParse<TransitionType>(transitionType, out var parsedType)
                ? parsedType
                : TransitionType.Immediate;

            var transitionInfo = new TransitionInfo {
                TransitionType = transitionTypeEnum,
                Background = background,
                Duration = duration != null ? float.Parse(duration) : 0.5f,
                Layout = layout,
            };

            RunTransition(transitionInfo).Forget();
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
            await UniTask.WhenAll(
                transitionInfo.Background != null ? _bg.SetBackground(transitionInfo.Background) : UniTask.CompletedTask
            );
            await UniTask.NextFrame();
            await UniTask.Delay(TimeSpan.FromSeconds(transitionInfo.Duration));
            Debug.Log($"Running transition: {transitionInfo.TransitionType} for {transitionInfo.Background}");

            _transitionCompletionSource.TrySetResult();
            _transitionCompletionSource = null;
        }

        public override void OnNodeExit(string nodeName) {
            foreach (var presenter in DialoguePresenters)
                presenter.OnNodeExit(nodeName);

            // free resources?
        }
    }
}
