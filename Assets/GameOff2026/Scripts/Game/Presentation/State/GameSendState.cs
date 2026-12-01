using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Common.Application;
using GameOff2026.Common.Domain.UseCase;
using GameOff2026.Common.Utility;
using GameOff2026.Game.Application;
using GameOff2026.Game.Domain.UseCase;

namespace GameOff2026.Game.Presentation.State
{
    public sealed class GameSendState : BaseGameState
    {
        private readonly DayUseCase _dayUseCase;
        private readonly GameModalUseCase _gameModalUseCase;
        private readonly LoadingUseCase _loadingUseCase;
        private readonly SendUseCase _sendUseCase;
        private readonly StaminaUseCase _staminaUseCase;

        public GameSendState(DayUseCase dayUseCase, LoadingUseCase loadingUseCase, SendUseCase sendUseCase,
            GameModalUseCase gameModalUseCase, StaminaUseCase staminaUseCase)
        {
            _dayUseCase = dayUseCase;
            _loadingUseCase = loadingUseCase;
            _sendUseCase = sendUseCase;
            _gameModalUseCase = gameModalUseCase;
            _staminaUseCase = staminaUseCase;
        }

        public override GameState state => GameState.Send;

        public override async UniTask<GameState> TickAsync(CancellationToken token)
        {
            // TODO: check online mode
            {
                await SendAsync(token);
            }

            return GameState.Finish;
        }

        private async UniTask SendAsync(CancellationToken token)
        {
            await _loadingUseCase.FadeAsync(Fade.In, token);

            var isClear = _dayUseCase.IsOverLastDay() || _staminaUseCase.IsEmpty();
            await (
                _sendUseCase.UpdateProgressAsync(isClear, token),
                _sendUseCase.SendScoreAsync(token)
            );

            // 更新後の Ranking が取得されるように暫定的な待機
            await UniTaskHelper.DelayAsync(1.0f, token);
            await _loadingUseCase.FadeAsync(Fade.Out, token);

            var modal = new GameModalVO(GameModalType.Ranking, Fade.In);
            await _gameModalUseCase.FadeAsync(modal, token);
        }
    }
}