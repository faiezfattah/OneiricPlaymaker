using System;
using System.Threading.Tasks;

namespace Oneiric.Theater {
    public struct Set : IAsyncDisposable, IDisposable {
        public string key { get; private set; }

        public Set(string key) {
            this.key = key;
        }

        public void Dispose() {
            _ = DisposeAsync();
        }

        public async ValueTask DisposeAsync() {
            await Theater.Instance.UnloadSetInternal(this);
        }
    }
}