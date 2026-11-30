using GameOff2026.Boot.Application;
using GameOff2026.Common.Application;
using GameOff2026.Common.Presentation.View.Button;
using UnityEngine;

namespace GameOff2026.Boot.Presentation.View.Button
{
    public sealed class BootModalButtonView : BaseModalButtonView<BootModalType>
    {
        protected override BaseModalVO<BootModalType> modal => new BootModalVO(modalType, fadeType);
        public BootModalType type => modal.type;
    }
}