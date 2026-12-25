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
        [Inject] MomentPlayer _mmtPlayer;
        [Inject] Canvas _canvas;
        [Inject] IObjectResolver _resolver;
        public void Start() {
            _runner.AddCommandHandler<string>("bg_set", _bg.SetBackground);
            // _runner.AddFunction<int>("test_int", TestInt);
            // _runner.AddCommandHandler<string>("mmt_play", _mmtPlayer.RunSetAsync);
        }
        public int TestInt() {
            return 23;
        }

        public void Dispose() {
            _runner.RemoveCommandHandler("bg_set");
            // _runner.RemoveFunction("test_int");
            // _runner.RemoveCommandHandler("mmt_play");
        }
    }
}
