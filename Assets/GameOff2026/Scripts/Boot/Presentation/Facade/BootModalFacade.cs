using System.Collections.Generic;
using GameOff2026.Boot.Application;
using GameOff2026.Boot.Presentation.View.Button;
using GameOff2026.Boot.Presentation.View.Modal;
using GameOff2026.Common.Presentation.Facade;

namespace GameOff2026.Boot.Presentation.Facade
{
    public sealed class BootModalFacade : BaseModalFacade<BootModalType>
    {
        public BootModalFacade(IEnumerable<BaseBootModalView> modals, IEnumerable<BootModalButtonView> buttons) : base(
            modals, buttons)
        {
        }
    }
}