using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;
using Yarn.Unity;
using Oneiric.Moment;
using UnityEngine.AddressableAssets;
using UnityEngine;

namespace Oneiric.Yarnball {
    public class RegisterCommand : IStartable, IDisposable {
        [Inject] DialogueRunner _runner;
        [Inject] BackgroundManager _bg;
        [Inject] BackgroundAssetProvider _bgProvider;
        [Inject] MomentPlayer _mmtPlayer;
        [Inject] Canvas _canvas;
        [Inject] IObjectResolver _resolver;
        GameObject? _bgInstance;
        public async Task SetBg(string name) {
            if (_bgInstance != null) {
                UnityEngine.Object.Destroy(_bgInstance);
            }
            var sprite = await _bgProvider.Load(name);
            _bg.SetBackground(sprite);
        }
        public async UniTask SetBgPrefab(string name) {
            if (_bgInstance != null) {
                UnityEngine.Object.Destroy(_bgInstance);
            }
            var prefab = await Addressables.LoadAssetAsync<GameObject>(name);
            _bgInstance = _resolver.Instantiate(prefab, _canvas.transform);
            
        }
        public void Start() {
            _runner.AddCommandHandler<string>("bg_set", SetBg);
            _runner.AddCommandHandler<string>("mmt_play", _mmtPlayer.RunSetAsync);
            _runner.AddCommandHandler<string>("bg_set_prefab", SetBgPrefab);
        }       

        public void Dispose() {
            _runner.RemoveCommandHandler("bg_set");
            _runner.RemoveCommandHandler("mmt_play");
            _runner.RemoveCommandHandler("bg_set_prefab");
        }
    }
}
