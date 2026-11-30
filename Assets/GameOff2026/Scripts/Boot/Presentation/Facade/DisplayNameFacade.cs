using GameOff2026.Boot.Presentation.View.Modal;
using R3;

namespace GameOff2026.Boot.Presentation.Facade
{
    public sealed class DisplayNameFacade
    {
        private readonly DisplayNameModalView _displayNameModalView;

        public DisplayNameFacade(DisplayNameModalView displayNameModalView)
        {
            _displayNameModalView = displayNameModalView;
        }

        public Observable<string> OnDecisionDisplayName() => _displayNameModalView.decisionDisplayName;
    }
}