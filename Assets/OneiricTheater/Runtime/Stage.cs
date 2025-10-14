using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Oneiric.Theater {
    public class Stage {
        public string key { get; private set; }
        public Stage(string key) {
            this.key = key;
        }
    }
    
}