using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;
using Yarn.Unity;
using Oneiric.Moment;
using UnityEngine.AddressableAssets;
using UnityEngine;

namespace Oneiric.Yarnball {
    public class RegisterCommand : IStartable, IDisposable {
        [Inject] DialogueRunner _runner;
        [Inject] BackgroundManager _bg;
        public void Start() {
            _runner.AddCommandHandler<string>("bg_set", _bg.SetBackground);
        }
        public int TestInt() {
            return 23;
        }

        public void Dispose() {
            _runner.RemoveCommandHandler("bg_set");
            _runner.RemoveCommandHandler("deco_add");
            _runner.RemoveCommandHandler("deco_clear");
            _runner.RemoveCommandHandler("deco_activate");
        }
    }
}
