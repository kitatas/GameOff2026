using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Common.Data.Entity;
using GameOff2026.Common.Domain.Repository;
using GameOff2026.Game.Application;
using GameOff2026.Game.Domain.Ports;
using MessagePipe;

namespace GameOff2026.Game.Domain.UseCase
{
    public sealed class RankingUseCase
    {
        private readonly UserEntity _userEntity;
        private readonly RankingPorts _rankingPorts;
        private readonly PlayFabRepository _playFabRepository;

        public RankingUseCase(UserEntity userEntity, RankingPorts rankingPorts, PlayFabRepository playFabRepository)
        {
            _userEntity = userEntity;
            _rankingPorts = rankingPorts;
            _playFabRepository = playFabRepository;
        }

        public IAsyncSubscriber<RankingVO> ranking => _rankingPorts.rankingSubscriber;

        public async UniTask PublishScoreRankingAsync(CancellationToken token)
        {
            var scoreRanking = await _playFabRepository.GetScoreRankingAsync(token);
            var entries = scoreRanking.entries
                .Select(x => new RankingEntryVO(x.rank, x.displayName, x.score, _userEntity.IsEqualEntityId(x.entityId)));

            await _rankingPorts.PublishRankingAsync(new RankingVO(entries), token);
        }
    }
}