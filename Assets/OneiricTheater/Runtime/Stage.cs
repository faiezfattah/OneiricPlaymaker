using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Oneiric.Theater {
    public struct Stage {
        public string key { get; private set; }
        public Stack<Set> activeSets;
        public Stage(string key) {
            this.key = key;
            activeSets = new Stack<Set>();
        }
        internal async UniTask DisposeInternal() {
            foreach (var set in activeSets) {
                await set.DisposeAsync();
            }
        }
    }
    
}