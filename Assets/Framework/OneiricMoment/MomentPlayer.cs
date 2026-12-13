using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace Oneiric.Moment {
    public class MomentPlayer {
        MomentLoader _loader = new();
        Canvas _canvas;
        public MomentPlayer(Canvas canvas) {
            _canvas = canvas;
        }
        [ContextMenu("Run Set")]
        public async UniTask RunSetAsync(string key) {
            var momentPrefab = await _loader.Load(key);

            var moment = Object.Instantiate(momentPrefab, _canvas.transform);

            await moment.InitializeAsync();

            await moment.RunSetAsync();

            await moment.DisposeAsync();

            Object.Destroy(moment.gameObject);
        }
    }
}
