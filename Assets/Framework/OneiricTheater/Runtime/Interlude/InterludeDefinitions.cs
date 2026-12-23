using UnityEngine;
using System;

namespace Oneiric.TheaterModule {
    
    [CreateAssetMenu(fileName = "InterludeDefinition", menuName = "Theater/Interlude")]
    public class InterludeDefinition : ScriptableObject {
        public InterludeEntry[] InterludeEntries;
    }
    [Serializable]
    public class InterludeEntry {
        public string Key;
        public Interlude Interlude;
    }
}