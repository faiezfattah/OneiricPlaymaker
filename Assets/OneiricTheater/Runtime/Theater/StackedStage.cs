using System.Collections.Generic;

namespace Oneiric.TheaterModule {
    public class StackedStage {
        Stack<Stage> _stackedStages = new();
        public int Count => _stackedStages.Count;
        public Stage Pop() {
            var stage = _stackedStages.Pop();
            return stage;
        }
        public void Push(Stage stage) {
            _stackedStages.Push(stage);
        }
        public Stage[] GetAllLoadedStages() {
            return _stackedStages.ToArray();
        }
    }
}