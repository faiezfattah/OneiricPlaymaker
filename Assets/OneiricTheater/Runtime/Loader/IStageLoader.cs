namespace Oneiric.TheaterModule {
    public interface IStageLoader {
        public IStageOperation LoadStage(string key);
        public IStageOperation UnloadStage(string key);
        public IStageOperation LoadStage(params string[] key);
        public IStageOperation UnloadStage(params string[] key);
    }
}