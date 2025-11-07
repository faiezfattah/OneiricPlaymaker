using System;
using Oneiric.SignalModule;
using UnityEngine;

public struct TestSignal : ISignal {
    public string message;
}
class SignalTest : MonoBehaviour, ISignalReceiver<TestSignal> {
    IDisposable channel;
    void Start() {
        // channel = Signal
        //     .Listen<TestSignal>(OnSignal)
        //     .Listen<TestSignal>(OnSignal);

        channel = Signal.Listen(this);
    }
    [ContextMenu("Emit Signal")]
    void EmitSignal() {
        Signal.Emit(new TestSignal { message = "Hello, Signal!" });
    }
    [ContextMenu("Dispose Channel")]
    void DisposeChannel() {
        channel.Dispose();
    }

    public void OnSignal(in TestSignal signal) {
        Debug.Log(signal.message);
    }
}