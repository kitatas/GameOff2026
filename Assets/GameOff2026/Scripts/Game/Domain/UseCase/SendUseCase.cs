using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Common.Domain.Repository;
using GameOff2026.Game.Data.Entity;

namespace GameOff2026.Game.Domain.UseCase
{
    public sealed class SendUseCase
    {
        private readonly MoneyEntity _moneyEntity;
        private readonly PlayFabRepository _playFabRepository;

        public SendUseCase(MoneyEntity moneyEntity, PlayFabRepository playFabRepository)
        {
            _moneyEntity = moneyEntity;
            _playFabRepository = playFabRepository;
        }

        public UniTask SendScoreAsync(CancellationToken token)
        {
            return _playFabRepository.UpdatePlayerScoreAsync(_moneyEntity.value, token);
        }
    }
}