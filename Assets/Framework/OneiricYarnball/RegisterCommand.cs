using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;
using Yarn.Unity;
using Oneiric.Moment;

namespace Oneiric.Yarnball {
    public class RegisterCommand : IStartable, IDisposable {
        [Inject] DialogueRunner _runner;
        [Inject] BackgroundManager _bg;
        [Inject] BackgroundAssetProvider _bgProvider;
        [Inject] MomentPlayer _mmtPlayer;
        public async Task SetBg(string name) {
            var sprite = await _bgProvider.Load(name);
            _bg.SetBackground(sprite);
        }
        public void Start() {
            _runner.AddCommandHandler<string>("bg_set", SetBg);
            _runner.AddCommandHandler<string>("mmt_play", _mmtPlayer.RunSetAsync);
        }       

        public void Dispose() {
            _runner.RemoveCommandHandler("bg_set");
            _runner.RemoveCommandHandler("mmt_play");
        }
    }
}
