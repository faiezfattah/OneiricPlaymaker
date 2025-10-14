namespace Oneiric.Signal {
    public interface ISignalReceiver<T> where T : ISignal {
        void OnSignal(in T signal);
    }

}