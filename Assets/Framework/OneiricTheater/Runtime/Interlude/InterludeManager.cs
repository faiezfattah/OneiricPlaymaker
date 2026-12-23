using System;
using Cysharp.Threading.Tasks;

using UnityEngine;

#nullable enable

namespace Oneiric.TheaterModule {
    public struct InterludeHandle {
        public string Key;
        public Interlude Interlude;
        internal InterludeManager interludeManager;
        public void SetProgress(float progress) {
            Interlude.OnLoading(progress);
        }
    }
    public class InterludeManager : MonoBehaviour{
        [SerializeField] InterludeDefinition _interludeDefinition;
        InterludeEntry[] _interludeInstances;
        Interlude _current;
        void Awake() {
            Initialize(transform);
        }
        public async UniTask<InterludeHandle> Begin(string key) {
            var instance = GetInterlude(key);
            await instance.InterludeIn();
            _current = instance;
            return new InterludeHandle {
                Key = key,
                Interlude = instance,
                interludeManager = this
            };
        }
        public async UniTask End() {
            if (_current == null) return;
            await _current.InterludeOut();
            _current = null;
        }
        public async UniTask Play(string key) {
            await Begin(key);
            await End();
        }
        public Interlude GetCurrent() => _current;
        void Initialize(Transform parent) {
            _interludeInstances = new InterludeEntry[_interludeDefinition.InterludeEntries.Length];
            for (int i = 0; i < _interludeDefinition.InterludeEntries.Length; i++) {
                _interludeInstances[i] = new InterludeEntry {
                    Key = _interludeDefinition.InterludeEntries[i].Key,
                    Interlude = Instantiate(_interludeDefinition.InterludeEntries[i].Interlude, parent)
                };
            }
        }
        Interlude GetInterlude(string key) {
            foreach (var entry in _interludeInstances) {
                if (entry.Key != key) continue;

                return entry.Interlude;
            }
            throw new Exception($"Interlude not found for key: {key}");
        }
    }
}
