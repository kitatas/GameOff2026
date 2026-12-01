using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameOff2026.Boot.Application;
using GameOff2026.Boot.Data.Entity;
using GameOff2026.Boot.Domain.Ports;
using GameOff2026.Boot.Domain.UseCase;
using GameOff2026.Common.Application;
using GameOff2026.Tests.EditMode.TestHelpers;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Boot.Domain.UseCase
{
    [TestFixture]
    public sealed class BootModalUseCaseTests
    {
        private FakeAsyncSubscriber<BaseModalTransitionVO<BootModalType>> _subscriber;
        private FakeAsyncPublisher<BaseModalTransitionVO<BootModalType>> _publisher;
        private BootModalEntity _entity;
        private BootModalUseCase _useCase;

        [SetUp]
        public void SetUp()
        {
            _subscriber = new FakeAsyncSubscriber<BaseModalTransitionVO<BootModalType>>();
            _publisher = new FakeAsyncPublisher<BaseModalTransitionVO<BootModalType>>();
            _entity = new BootModalEntity();
            var ports = new BootModalPorts(_subscriber, _publisher);
            _useCase = new BootModalUseCase(_entity, ports);
        }

        [Test]
        public void Subscriber_AfterConstruction_ExposesPortsSubscriber()
        {
            Assert.AreSame(_subscriber, _useCase.subscriber);
        }

        [Test]
        public async Task FadeAsync_ValidModal_PublishesTransitionAndUpdatesEntity()
        {
            var modal = new BootModalVO(BootModalType.Name, Fade.InOut);
            using var source = new CancellationTokenSource();

            await _useCase.FadeAsync(modal, source.Token).AsTask();

            Assert.AreEqual(1, _publisher.PublishCount);
            Assert.AreEqual(source.Token, _publisher.tokens[0]);
            var actual = (BootModalTransitionVO)_publisher.LastPublished;
            Assert.AreEqual(BootModalType.Name, actual.type);
            Assert.AreEqual(Fade.InOut, actual.transition.fade);
            Assert.AreEqual(BootModalConfig.FADE_DURATION, actual.transition.duration);
            Assert.AreSame(actual, _entity.value);
        }
    }
}

