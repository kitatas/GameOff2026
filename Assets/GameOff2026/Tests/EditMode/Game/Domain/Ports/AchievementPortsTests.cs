using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameOff2026.Game.Application;
using GameOff2026.Game.Domain.Ports;
using GameOff2026.Tests.EditMode.TestHelpers;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Game.Domain.Ports
{
    [TestFixture]
    public sealed class AchievementPortsTests
    {
        [Test]
        public void Constructor_SubscriberProvided_ExposesSubscriber()
        {
            var subscriber = new FakeAsyncSubscriber<IEnumerable<AchievementContentVO>>();
            var publisher = new FakeAsyncPublisher<IEnumerable<AchievementContentVO>>();
            var ports = new AchievementPorts(subscriber, publisher);

            Assert.AreSame(subscriber, ports.achievementContentsSubscriber);
        }

        [Test]
        public async Task PublishAchievementContentsAsync_ValidMessage_PublishesMessageAndCancellationToken()
        {
            var subscriber = new FakeAsyncSubscriber<IEnumerable<AchievementContentVO>>();
            var publisher = new FakeAsyncPublisher<IEnumerable<AchievementContentVO>>();
            var ports = new AchievementPorts(subscriber, publisher);
            var achievement = new AchievementVO(5, 4, 100);
            IEnumerable<AchievementContentVO> contents = new List<AchievementContentVO>
            {
                new(achievement, true, "Clear 100 floors"),
            };
            using var source = new CancellationTokenSource();

            await ports.PublishAchievementContentsAsync(contents, source.Token).AsTask();

            Assert.AreEqual(1, publisher.PublishCount);
            Assert.AreSame(contents, publisher.LastPublished);
            Assert.AreEqual(source.Token, publisher.tokens[0]);
        }
    }
}

