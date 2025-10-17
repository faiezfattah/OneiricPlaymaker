using System;
using System.Collections.Generic;

namespace Oneiric.Theater {
    /// <summary>
    /// A Stage represents a loaded scene in the Theater system.
    /// It can contain multiple Sets
    /// </summary>
    public class Stage {
        public string key { get; private set; }
        public Stack<Set> sets { get; private set; } = new Stack<Set>();
        public Stage(string key) {
            this.key = key;
        }
        public void AddSet(Set set) {
            sets.Push(set); // delegate to Theater
        }
        public void PopSet(Set set) {
            sets.Pop(); // delegate to Theater
        }
        public void Remove(Set set) {
            bool found = false;
            foreach (var s in sets) {
                if (s.key == set.key) {
                    found = true;
                    break;
                }
            }
            if (!found) throw new Exception("Set not exist");

            foreach (var s in sets) {
                if (s.key == set.key) {
                    break;
                }
                sets.Pop();
            }
        }
    }
    
}