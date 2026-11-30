using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Game.Application;
using GameOff2026.Game.Presentation.View;

namespace GameOff2026.Game.Presentation.Facade
{
    public sealed class AchievementFacade
    {
        private readonly AchievementView _achievementView;

        public AchievementFacade(AchievementView achievementView)
        {
            _achievementView = achievementView;
        }

        public UniTask RenderAsync(IEnumerable<AchievementContentVO> achievementContents, CancellationToken token)
        {
            _achievementView.Refresh();
            _achievementView.Render(achievementContents);
            return UniTask.Yield(token);
        }
    }
}