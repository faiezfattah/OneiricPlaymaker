using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Oneiric.Theater {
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