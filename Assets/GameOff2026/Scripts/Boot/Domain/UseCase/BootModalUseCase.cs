using GameOff2026.Boot.Application;
using GameOff2026.Boot.Data.Entity;
using GameOff2026.Boot.Domain.Ports;
using GameOff2026.Common.Application;
using GameOff2026.Common.Domain.UseCase;

namespace GameOff2026.Boot.Domain.UseCase
{
    public sealed class BootModalUseCase : BaseModalUseCase<BootModalType>
    {
        public BootModalUseCase(BootModalEntity entity, BootModalPorts ports) : base(entity, ports)
        {
        }

        protected override BaseModalTransitionVO<BootModalType> GetModalTransition(BaseModalVO<BootModalType> modal)
        {
            return BootModalTransitionVO.Create(modal as BootModalVO, BootModalConfig.FADE_DURATION);
        }
    }
}