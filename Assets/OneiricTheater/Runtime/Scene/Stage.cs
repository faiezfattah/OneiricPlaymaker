using System.Collections.Generic;

namespace Oneiric.Theater {
    /// <summary>
    /// A Stage represents a loaded scene in the Theater system.
    /// It can contain multiple Sets
    /// </summary>
    public class Stage {
        public string key { get; private set; }
        public List<Set> sets { get; private set; } = new List<Set>();
        public Stage(string key) {
            this.key = key;
        }
        public void AddSet(Set set) {
            sets.Add(set); // delegate to Theater
        }
        public void RemoveSet(Set set) {
            sets.Remove(set); // delegate to Theater
        }
    }
    
}