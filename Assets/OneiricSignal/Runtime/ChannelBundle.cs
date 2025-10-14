using System;
using System.Collections.Generic;
using UnityEngine;

namespace Oneiric.Signal {
    public class ChannelBundle : IDisposable {
        List<IDisposable> _subcription = new();
        bool _isDisposed = false;
        public ChannelBundle() {
            _subcription = new(5);
        }
        public ChannelBundle(int capacity) {
            _subcription = new(capacity);
        }
        public ChannelBundle Listen<T>(Signal.SignalHandler<T> handler) where T : ISignal {
            var listener = Signal.Listen(handler);
            return Add(listener);
        }
        public ChannelBundle Add(IDisposable disposable) {
            if (_isDisposed) {
                Debug.LogWarning("trying to use disposed subscription bag. do not dynamically change subscription with this it may cause race condition problems. if you cant figure out how to fix your problem just contact fafa.");
                disposable.Dispose();
            }
            _subcription.Add(disposable);
            return this;
        }
        public void Dispose() {
            if (_isDisposed) {
                Debug.LogWarning("trying to use disposed subscription bag. do not dynamically change subscription with this it may cause race condition problems. if you cant figure out how to fix your problem just contact fafa.");
            }

            foreach (var subs in _subcription) {
                subs.Dispose();
            }
            _subcription = null;
            _isDisposed = true;
        }
    }
}