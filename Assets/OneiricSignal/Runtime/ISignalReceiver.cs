namespace Oneiric.SignalModule {
    public interface ISignalReceiver<T> where T : ISignal {
        void OnSignal(in T signal);
    }
    public interface ISignalReceiver {
        void OnSignal(in ISignal signal);
    }
}