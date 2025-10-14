namespace Oneiric.Theater {
    public struct TheaterResult {
        public TheaterResultCode code { get; private set; }
        public TheaterResult(TheaterResultCode code = TheaterResultCode.Success) {
            this.code = code;
        }
        public readonly bool Success => code == TheaterResultCode.Success;
    }
    public struct TheaterResult<T> where T : struct {
        public TheaterResultCode code { get; private set; }
        public T value { get; private set; }
        public TheaterResult(T value) {
            this.value = value;
            this.code = TheaterResultCode.Success;
        }
        public TheaterResult(TheaterResultCode code) {
            this.code = code;
            this.value = default;
        }
        public readonly bool Success => code == TheaterResultCode.Success;
    }
}