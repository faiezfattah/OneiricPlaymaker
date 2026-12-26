using UnityEngine;
using Yarn.Unity;
using VContainer;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Threading;
using LitMotion;
using LitMotion.Extensions;
namespace Game.QTE {
    // lifetime: scoped to prefabs
    public class QTELayout : MonoBehaviour {
        [Inject] DialogueRunner _runner;
        [Inject] InputSystem_Actions _input;
        public RectTransform Root;
        public RectTransform ContainerPrefab;
        public Image ArrowUpPrefab;
        int _previousSuccessCount;
        static QTELayout _instance;
        void Awake() {
            _instance = this;
        }
        void OnDestroy() {
            _instance = null;
        }
        public YarnTask<int> RunQTE(int stepCount) {
            return Internal_RunQTE(stepCount);
        }
        [YarnCommand("qte_c")]
        public static async YarnTask QTE_Command(int stepCount) {
            var successCount = await _instance.Internal_RunQTE(stepCount);
            _instance._previousSuccessCount = successCount;
        }
        [YarnFunction("get_qte_result")]
        public static int GetPreviousSuccessCount() {
            return _instance._previousSuccessCount;
        }
        [YarnFunction("run_qte_s")]
        public static async YarnTask<int> S_RunQTE(int stepCount) {
            var successCount = await _instance.Internal_RunQTE(stepCount);
            _instance._previousSuccessCount = successCount;
            return successCount;
        }
        public async YarnTask<int> Internal_RunQTE(int stepCount) {
            Debug.Log($"Running QTE with {stepCount} steps");
            var container = Instantiate(ContainerPrefab, Root);
            var steps = new ArrowDirection[stepCount];
            var images = new Image[stepCount];

            for (var i = 0; i < stepCount; i++) {
                var arrow = Instantiate(ArrowUpPrefab, container);
                var direction = GetRandomArrowDirection();
                steps[i] = direction;
                images[i] = arrow;
                arrow.transform.localRotation = Quaternion.Euler(0, 0, (int)direction * 90);
            }
            int successCount = 0;

            for (var i = 0; i < stepCount; i++) {
                var step = steps[i];
                var input = await WaitForPerformedAsync(_input.Player.QTE);
                if (!input.HasValue) break;

                Debug.Log($"Expected: {step}, got: {input.Value}");

                var success = input.Value switch {
                    { x: 0, y: 1 } => step == ArrowDirection.Up,
                    { x: 0, y: -1 } => step == ArrowDirection.Down,
                    { x: 1, y: 0 } => step == ArrowDirection.Left,
                    { x: -1, y: 0 } => step == ArrowDirection.Right,
                    _ => false,
                };
                if (success) {
                    successCount++;
                }
                var img = images[i];
                LMotion.Create(Vector3.one, Vector3.one * 0.9f, 0.2f)
                    .WithLoops(2, LoopType.Yoyo)
                    .WithEase(Ease.OutCubic)
                    .BindToLocalScale(img.rectTransform)
                    .AddTo(img)
                    .ToUniTask().Forget();
                img.CrossFadeAlpha(0.5f, 0.2f, true);
            }

            Destroy(container.gameObject);
            return successCount;
        }
        ArrowDirection GetRandomArrowDirection() {
            return (ArrowDirection)Random.Range(0, 4);
        }
        enum ArrowDirection {
            Up = 0,
            Right = 1,
            Down = 2,
            Left = 3,
        }

        // TODO: make into extension method
        public static async UniTask<Vector2?> WaitForPerformedAsync(InputAction action, CancellationToken ct = default) {
            var tcs = new UniTaskCompletionSource<Vector2>();

            void OnPerformed(InputAction.CallbackContext ctx) => tcs.TrySetResult(ctx.ReadValue<Vector2>());

            action.performed += OnPerformed;
            using var registration = ct.Register(() => tcs.TrySetCanceled(ct));

            var (cancelled, ctx) = await tcs.Task.SuppressCancellationThrow();
            action.performed -= OnPerformed;

            if (cancelled) return null;
            else return ctx;
        }

    }
}
