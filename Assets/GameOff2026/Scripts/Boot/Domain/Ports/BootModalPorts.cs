using GameOff2026.Boot.Application;
using GameOff2026.Common.Application;
using GameOff2026.Common.Domain.Ports;
using MessagePipe;

namespace GameOff2026.Boot.Domain.Ports
{
    public sealed class BootModalPorts : BasePubSubPorts<BaseModalTransitionVO<BootModalType>>
    {
        public BootModalPorts(IAsyncSubscriber<BaseModalTransitionVO<BootModalType>> subscriber,
            IAsyncPublisher<BaseModalTransitionVO<BootModalType>> publisher) : base(subscriber, publisher)
        {
        }
    }
}