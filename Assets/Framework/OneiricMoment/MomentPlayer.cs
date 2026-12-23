using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Oneiric.Moment {
    public class MomentPlayer {
        MomentLoader _loader = new();
        Canvas _canvas;
        IObjectResolver _resolver;
        public MomentPlayer(Canvas canvas, IObjectResolver resolver) {
            _canvas = canvas;
            _resolver = resolver;
        }
        [ContextMenu("Run Set")]
        public async UniTask RunSetAsync(string key) {
            var momentPrefab = await _loader.Load(key);

            var moment = _resolver.Instantiate(momentPrefab, _canvas.transform);

            await moment.InitializeAsync();

            await moment.RunSetAsync();

            await moment.DisposeAsync();

            Object.Destroy(moment.gameObject);
        }
    }
}
