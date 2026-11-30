using GameOff2026.Common.Application;
using GameOff2026.Game.Presentation.View;
using R3;

namespace GameOff2026.Game.Presentation.Facade
{
    public sealed class AccountFacade
    {
        private readonly DisplayNameView _displayNameView;

        public AccountFacade(DisplayNameView displayNameView)
        {
            _displayNameView = displayNameView;
        }

        public Observable<string> OnDecisionDisplayName() => _displayNameView.decisionDisplayName;

        public void Render(UserVO user)
        {
            _displayNameView.Render(user.playFabUser.displayName.value);
        }
    }
}