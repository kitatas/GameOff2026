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
        private readonly FinishUseCase _finishUseCase;
        private readonly GameModalUseCase _gameModalUseCase;
        private readonly LoadingUseCase _loadingUseCase;
        private readonly SendUseCase _sendUseCase;

        public GameSendState(FinishUseCase finishUseCase, LoadingUseCase loadingUseCase, SendUseCase sendUseCase,
            GameModalUseCase gameModalUseCase)
        {
            _finishUseCase = finishUseCase;
            _loadingUseCase = loadingUseCase;
            _sendUseCase = sendUseCase;
            _gameModalUseCase = gameModalUseCase;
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

            await (
                _sendUseCase.UpdateProgressAsync(_finishUseCase.IsClear(), token),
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