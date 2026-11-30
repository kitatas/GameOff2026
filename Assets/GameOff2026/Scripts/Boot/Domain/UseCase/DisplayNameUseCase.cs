using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Common.Application;
using R3;

namespace GameOff2026.Boot.Domain.UseCase
{
    public sealed class DisplayNameUseCase : IDisposable
    {
        private readonly Subject<string> _displayName;

        public DisplayNameUseCase()
        {
            _displayName = new Subject<string>();
        }

        public void HandleDisplayName(string name)
        {
            _displayName?.OnNext(name);
        }

        public async UniTask<UserDisplayNameVO> DecideAsync(CancellationToken token)
        {
            var name = await _displayName.FirstAsync(token);
            return new UserDisplayNameVO(name);
        }

        void IDisposable.Dispose()
        {
            _displayName?.Dispose();
        }
    }
}