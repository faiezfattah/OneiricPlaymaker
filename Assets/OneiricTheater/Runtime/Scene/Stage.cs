using System;
using System.Collections.Generic;

namespace Oneiric.Theater {
    /// <summary>
    /// A Stage represents a loaded scene in the Theater system.
    /// It can contain multiple Sets
    /// </summary>
    public class Stage {
        public string key { get; private set; }
        public Stage(string key) {
            this.key = key;
        }
    }
    
}