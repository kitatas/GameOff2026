using System.Collections.Generic;
using System.Linq;
using GameOff2026.Common.Application;
using GameOff2026.Common.Presentation.View.Button;
using R3;

namespace GameOff2026.Common.Presentation.Facade
{
    public sealed class ButtonFacade
    {
        private readonly IEnumerable<BaseButtonView> _buttons;

        public ButtonFacade(IEnumerable<BaseButtonView> buttons)
        {
            _buttons = buttons
                .Where(x => x.isInitialized == false);
        }

        public IEnumerable<Observable<SeType>> OnClickAsObservables()
            => _buttons.Select(x => x.click);

        public void Init()
        {
            foreach (var button in _buttons)
            {
                button.Init();
            }
        }
    }
}