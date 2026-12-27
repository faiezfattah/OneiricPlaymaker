using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Oneiric.Commons;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Yarn.Unity;

namespace Oneiric.Yarnball {
    public class DecorationManager : IInitializable, IDisposable {
        PrefabLoader<Decoration> _decoLoader = new("deco/");
        [Inject] IObjectResolver _resolver;
        [Inject] Canvas _canvas;
        [Inject] DialogueRunner _runner;
        List<Decoration> _decorations = new();
        public void Initialize() {
            _runner.AddCommandHandler<string>("deco_add", (args) => AddDeco(args));
            _runner.AddCommandHandler("deco_clear", () => ClearDecorations());
            _runner.AddCommandHandler<string>("deco_activate", (args) => ActivateDeco(args));
        }

        public void Dispose() {
            if (_runner == null) return;
            _runner.RemoveCommandHandler("deco_add");
            _runner.RemoveCommandHandler("deco_clear");
            _runner.RemoveCommandHandler("deco_activate");
        }
        
        public async UniTask AddDeco(string name) {
            var deco = await _decoLoader.Load(name);
            var instance = _resolver.Instantiate(deco);
            instance.name = name; // engine calls
            instance.transform.SetParent(_canvas.transform, false);
            _decorations.Add(instance);
        }
        public void ClearDecorations() {
            foreach (var deco in _decorations)
                UnityEngine.Object.Destroy(deco.gameObject);
            _decorations.Clear();
        }
        public void ActivateDeco(string name) {
            foreach (var deco in _decorations) {
                Debug.Log($"Checking deco: {deco.name} for {name}");
                if (deco.name == name) {
                    deco.Activate();
                    return;
                }
            }
            throw new KeyNotFoundException($"Decoration '{name}' not found");
        }
    }
}
