using System;
using UnityEngine;

namespace Oneiric.SignalModule {
    public struct Channel<T> : IDisposable where T : ISignal {
        Signal.SignalHandler<T> _handler;
        bool _isDisposed;
        public Channel(Signal.SignalHandler<T> handler) {
            _handler = handler;
            _isDisposed = false;
        }
        public ChannelBundle Listen<S>(Signal.SignalHandler<S> handler) where S : ISignal {
            var listener = Signal.Listen(handler);
            return new ChannelBundle().Add(this).Add(listener);
        }
        public ChannelBundle Listen<S>(ISignalReceiver<S> handler) where S : ISignal {
            var listener = Signal.Listen(handler);
            return new ChannelBundle().Add(this).Add(listener);
        }
        public void Dispose() {
            if (_isDisposed) {
                Debug.LogWarning("trying to use disposed channel. do not dynamically change subscription with this it may cause race condition problems.");
                return;
            }

            Signal.Unlisten(_handler);
            _isDisposed = true;
        }
    }
}