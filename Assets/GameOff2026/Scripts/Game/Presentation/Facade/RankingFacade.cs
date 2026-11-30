using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Game.Application;
using GameOff2026.Game.Presentation.View;

namespace GameOff2026.Game.Presentation.Facade
{
    public sealed class RankingFacade
    {
        private readonly RankingView _rankingView;

        public RankingFacade(RankingView rankingView)
        {
            _rankingView = rankingView;
        }

        public UniTask RenderAsync(RankingVO scoreRanking, CancellationToken token)
        {
            _rankingView.Refresh();
            _rankingView.Render(scoreRanking);
            return UniTask.Yield(token);
        }
    }
}