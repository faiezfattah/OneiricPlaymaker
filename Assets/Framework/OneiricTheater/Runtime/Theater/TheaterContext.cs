using System.Collections.Generic;
using Cysharp.Threading.Tasks;

#nullable enable
namespace Oneiric.TheaterModule {
    public class TheaterContext : ITheaterContextBuilderOption {
        public Stage Root { get; private set;}
        public List<ICue> Cues { get; private set; } = new();
        public TheaterContext(Stage root, List<ICue> cues) {
            Root = root;
            Cues = cues;
        }
        public TheaterContext(Stage root) {
            Root = root;
        }
        
        public ICue? GetCue<T>() where T : ICue {
            foreach (var cue in Cues) {
                if (cue is T matchedCue) {
                    return matchedCue;
                }
            }
            return default;
        }
        public IReadOnlyList<ICue> GetAllCues() => Cues;
        public ITheaterContextBuilderOption AddCue(ICue cue) {
            Cues.Add(cue);
            return this;
        }
        public void Switch() =>
            TheaterSingleton.Instance.SwitchTheaterInternal(this).Forget();
        
        public UniTask SwitchAsync() =>
            TheaterSingleton.Instance.SwitchTheaterInternal(this);
        
    }
    public interface ITheaterContextBuilderOption {
        ITheaterContextBuilderOption AddCue(ICue cue);
        void Switch();
        UniTask SwitchAsync();
    }
    public interface ICue {}
}