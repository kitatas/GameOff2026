using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Common.Application;
using GameOff2026.Common.Domain.UseCase;
using GameOff2026.Game.Application;
using GameOff2026.Game.Domain.UseCase;

namespace GameOff2026.Game.Presentation.State
{
    public sealed class GameInitState : BaseGameState
    {
        private readonly AchievementUseCase _achievementUseCase;
        private readonly BgmUseCase _bgmUseCase;
        private readonly DateUseCase _dateUseCase;
        private readonly DayUseCase _dayUseCase;
        private readonly FinishUseCase _finishUseCase;
        private readonly FloorUseCase _floorUseCase;
        private readonly HudRootUseCase _hudRootUseCase;
        private readonly MoneyUseCase _moneyUseCase;
        private readonly RankingUseCase _rankingUseCase;
        private readonly ShopUseCase _shopUseCase;
        private readonly StaminaUseCase _staminaUseCase;
        private readonly TapScreenUseCase _tapScreenUseCase;
        private readonly TreasureUseCase _treasureUseCase;

        public GameInitState(AchievementUseCase achievementUseCase, BgmUseCase bgmUseCase, DateUseCase dateUseCase,
            DayUseCase dayUseCase, FinishUseCase finishUseCase, FloorUseCase floorUseCase,
            HudRootUseCase hudRootUseCase, MoneyUseCase moneyUseCase, RankingUseCase rankingUseCase,
            ShopUseCase shopUseCase, StaminaUseCase staminaUseCase, TapScreenUseCase tapScreenUseCase,
            TreasureUseCase treasureUseCase)
        {
            _achievementUseCase = achievementUseCase;
            _bgmUseCase = bgmUseCase;
            _dateUseCase = dateUseCase;
            _dayUseCase = dayUseCase;
            _floorUseCase = floorUseCase;
            _finishUseCase = finishUseCase;
            _hudRootUseCase = hudRootUseCase;
            _moneyUseCase = moneyUseCase;
            _rankingUseCase = rankingUseCase;
            _shopUseCase = shopUseCase;
            _staminaUseCase = staminaUseCase;
            _tapScreenUseCase = tapScreenUseCase;
            _treasureUseCase = treasureUseCase;
        }

        public override GameState state => GameState.Init;

        public override async UniTask InitAsync(CancellationToken token)
        {
            await (
                _hudRootUseCase.InitAsync(token)
            );
        }

        public override async UniTask EnterAsync(CancellationToken token)
        {
            _bgmUseCase.Play(BgmType.Top);
            _floorUseCase.Init();
            _moneyUseCase.Init();
            _dayUseCase.Init();
            _finishUseCase.Init();
            _shopUseCase.Init();
            _staminaUseCase.Init();
            _treasureUseCase.Init();

            await (
                _achievementUseCase.PublishAchievementContentsAsync(token),
                _dateUseCase.InitAsync(token),
                _hudRootUseCase.FadeAsync(Fade.Out, token),
                _shopUseCase.PublishShopsAsync(token),
                _tapScreenUseCase.FadeAsync(Fade.In, token)
            );

            await _rankingUseCase.PublishScoreRankingAsync(token);
        }

        public override async UniTask<GameState> TickAsync(CancellationToken token)
        {
            await _tapScreenUseCase.WaitForTapScreenAsync(token);
            return GameState.Return;
        }

        public override async UniTask ExitAsync(CancellationToken token)
        {
            await (
                _hudRootUseCase.FadeAsync(Fade.In, token),
                _tapScreenUseCase.FadeAsync(Fade.Out, token)
            );

            _bgmUseCase.Play(BgmType.Game);
        }
    }
}