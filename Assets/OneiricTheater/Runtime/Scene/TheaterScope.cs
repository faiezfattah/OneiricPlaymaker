using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Oneiric.TheaterModule {
    public struct TheaterScope {
        public List<Stage> stagesToLoad;
        public Stage rootStage;
        public TheaterScope(Stage rootStage) {
            stagesToLoad = new List<Stage>();
            this.rootStage = rootStage;
        }
        public UniTask Execute() {
            return TheaterSingleton.Instance.OpenTheaterInternal(this);
        }
        public TheaterScope AddAdditiveStage(string key) {
            stagesToLoad.Add(new Stage(key));
            return this;
        }
        public TheaterScope ChangeRootStageTo(string key) {
            rootStage = new Stage(key);
            return this;
        }
        public static TheaterScope Create() {
            return new TheaterScope(Theater.CurrentRoot);
        }
    }
}