using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Game.Application;
using MessagePipe;

namespace GameOff2026.Game.Domain.Ports
{
    public sealed class RankingPorts
    {
        public readonly IAsyncSubscriber<RankingVO> rankingSubscriber;
        private readonly IAsyncPublisher<RankingVO> _rankingPublisher;

        public RankingPorts(IAsyncSubscriber<RankingVO> rankingSubscriber,
            IAsyncPublisher<RankingVO> rankingPublisher)
        {
            this.rankingSubscriber = rankingSubscriber;
            _rankingPublisher = rankingPublisher;
        }

        public UniTask PublishRankingAsync(RankingVO ranking, CancellationToken token)
        {
            return _rankingPublisher.PublishAsync(ranking, token);
        }
    }
}