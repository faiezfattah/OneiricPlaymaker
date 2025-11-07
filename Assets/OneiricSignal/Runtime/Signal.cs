using System;
using System.Collections.Generic;
using UnityEngine;

namespace Oneiric.SignalModule {
    public static class Signal {
        public static Dictionary<Type, List<Delegate>> listeners = new Dictionary<Type, List<Delegate>>();
        public static Dictionary<Type, List<ISignalReceiver>> receivers = new Dictionary<Type, List<ISignalReceiver>>();

        public static void Emit<T>(T signal) where T : ISignal {
            var type = typeof(T);
            if (listeners.TryGetValue(type, out var list)) {
                foreach (var handler in list) {
                    if (handler is SignalHandler<T> signalHandler) {
                        signalHandler(in signal);
                    }
                }
            }
        }

        public delegate void SignalHandler<T>(in T signal) where T : ISignal;
        public static Channel<T> Listen<T>(SignalHandler<T> handler) where T : ISignal {
            var type = typeof(T);
            if (!listeners.TryGetValue(type, out var list)) {
                list = new List<Delegate>();
                listeners[type] = list;
            }
            list.Add(handler);
            return new Channel<T>(handler);
        }
        public static void Unlisten<T>(SignalHandler<T> handler) where T : ISignal {
            var type = typeof(T);
            if (listeners.TryGetValue(type, out var list)) {
                list.Remove(handler);
                if (list.Count == 0) {
                    listeners.Remove(type);
                }
            }
        }

        public static Channel<T> Listen<T>(ISignalReceiver<T> receiver) where T : ISignal {
            return Listen<T>(receiver.OnSignal);
        }
        public static void Unlisten<T>(ISignalReceiver<T> receiver) where T : ISignal {
            Unlisten<T>(receiver.OnSignal);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void ClearListeners() {
            listeners.Clear();
            receivers.Clear();
        }
    }
}