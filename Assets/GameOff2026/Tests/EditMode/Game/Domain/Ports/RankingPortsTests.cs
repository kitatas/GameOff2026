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
    public sealed class RankingPortsTests
    {
        [Test]
        public void Constructor_SubscriberProvided_ExposesSubscriber()
        {
            var subscriber = new FakeAsyncSubscriber<RankingVO>();
            var publisher = new FakeAsyncPublisher<RankingVO>();
            var ports = new RankingPorts(subscriber, publisher);

            Assert.AreSame(subscriber, ports.rankingSubscriber);
        }

        [Test]
        public async Task PublishRankingAsync_ValidMessage_PublishesMessageAndCancellationToken()
        {
            var subscriber = new FakeAsyncSubscriber<RankingVO>();
            var publisher = new FakeAsyncPublisher<RankingVO>();
            var ports = new RankingPorts(subscriber, publisher);
            var entries = new List<RankingEntryVO>
            {
                new(1, "Player", "100", true),
            };
            var ranking = new RankingVO(entries);
            using var source = new CancellationTokenSource();

            await ports.PublishRankingAsync(ranking, source.Token).AsTask();

            Assert.AreEqual(1, publisher.PublishCount);
            Assert.AreSame(ranking, publisher.LastPublished);
            Assert.AreEqual(source.Token, publisher.tokens[0]);
        }
    }
}

