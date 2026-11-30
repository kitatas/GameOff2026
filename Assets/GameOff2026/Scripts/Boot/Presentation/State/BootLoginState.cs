using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Boot.Application;
using GameOff2026.Boot.Domain.UseCase;
using GameOff2026.Common.Application;
using GameOff2026.Common.Domain.UseCase;

namespace GameOff2026.Boot.Presentation.State
{
    public sealed class BootLoginState : BaseBootState
    {
        private readonly BootModalUseCase _bootModalUseCase;
        private readonly DisplayNameUseCase _displayNameUseCase;
        private readonly LoadingUseCase _loadingUseCase;
        private readonly LoginUseCase _loginUseCase;

        public BootLoginState(BootModalUseCase bootModalUseCase, DisplayNameUseCase displayNameUseCase,
            LoadingUseCase loadingUseCase, LoginUseCase loginUseCase)
        {
            _bootModalUseCase = bootModalUseCase;
            _displayNameUseCase = displayNameUseCase;
            _loadingUseCase = loadingUseCase;
            _loginUseCase = loginUseCase;
        }

        public override BootState state => BootState.Login;

        public override async UniTask<BootState> TickAsync(CancellationToken token)
        {
            await _loadingUseCase.FadeAsync(Fade.In, token);

            return await LoginAsync(token);
        }

        private async UniTask<BootState> LoginAsync(CancellationToken token)
        {
            var loginResult = await _loginUseCase.LoginAsync(token);
            if (!loginResult.isSuccess) throw new RetryExceptionVO(ExceptionConfig.FAILED_TO_LOGIN);

            // TODO: check app ver

            if (!loginResult.isRegistered)
            {
                await _loadingUseCase.FadeAsync(Fade.Out, token);

                var modal = new BootModalVO(BootModalType.Name, Fade.In);
                await _bootModalUseCase.FadeAsync(modal, token);

                var userDisplayName = await _displayNameUseCase.DecideAsync(token);

                await _loadingUseCase.FadeAsync(Fade.In, token);
                await _loginUseCase.RegisterAsync(userDisplayName, token);
            }

            await _loadingUseCase.FadeAsync(Fade.Out, token);

            return BootState.Load;
        }

        // TODO: offline mode
    }
}