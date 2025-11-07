using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace Oneiric.TheaterModule {
    /// <summary>
    /// A Stage represents a loaded scene in the Theater system.
    /// It can contain multiple Sets
    /// </summary>
    public class Stage {
        public readonly string key;
        public readonly Scene scene;

        public Stage(string key) {
            this.key = key;
        }
        
        public Stage(string key, Scene scene) {
            this.key = key;
        }
    }
    
}