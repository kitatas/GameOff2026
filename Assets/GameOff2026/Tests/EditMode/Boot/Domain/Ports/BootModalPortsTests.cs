using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameOff2026.Boot.Application;
using GameOff2026.Boot.Domain.Ports;
using GameOff2026.Common.Application;
using GameOff2026.Tests.EditMode.TestHelpers;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Boot.Domain.Ports
{
    [TestFixture]
    public sealed class BootModalPortsTests
    {
        [Test]
        public async Task PublishAsync_BootModalTransition_PublishesSameValue()
        {
            var publisher = new FakeAsyncPublisher<BaseModalTransitionVO<BootModalType>>();
            var ports = new BootModalPorts(new FakeAsyncSubscriber<BaseModalTransitionVO<BootModalType>>(), publisher);
            var transition = BootModalTransitionVO.Create(BootModalType.Name, Fade.In, 0.25f);
            using var source = new CancellationTokenSource();

            await ports.PublishAsync(transition, source.Token).AsTask();

            Assert.AreSame(transition, publisher.LastPublished);
            Assert.AreEqual(source.Token, publisher.tokens[0]);
        }

        [Test]
        public void Constructor_Subscriber_ExposesProvidedSubscriber()
        {
            var subscriber = new FakeAsyncSubscriber<BaseModalTransitionVO<BootModalType>>();
            var ports = new BootModalPorts(subscriber, new FakeAsyncPublisher<BaseModalTransitionVO<BootModalType>>());

            Assert.AreSame(subscriber, ports.subscriber);
        }
    }
}

