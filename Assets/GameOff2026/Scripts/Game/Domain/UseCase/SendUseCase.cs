using System.Threading;
using Cysharp.Threading.Tasks;
using FastEnumUtility;
using GameOff2026.Common.Application;
using GameOff2026.Common.Data.Entity;
using GameOff2026.Common.Domain.Repository;
using GameOff2026.Game.Application;
using GameOff2026.Game.Data.Entity;
using UnityEngine;

namespace GameOff2026.Game.Domain.UseCase
{
    public sealed class SendUseCase
    {
        private readonly FloorEntity _floorEntity;
        private readonly MoneyEntity _moneyEntity;
        private readonly TreasureEntity _treasureEntity;
        private readonly UserEntity _userEntity;
        private readonly PlayFabRepository _playFabRepository;

        public SendUseCase(FloorEntity floorEntity, MoneyEntity moneyEntity, TreasureEntity treasureEntity,
            UserEntity userEntity, PlayFabRepository playFabRepository)
        {
            _floorEntity = floorEntity;
            _moneyEntity = moneyEntity;
            _treasureEntity = treasureEntity;
            _userEntity = userEntity;
            _playFabRepository = playFabRepository;
        }

        public UniTask UpdateProgressAsync(bool isClear, CancellationToken token)
        {
            var progresses = new ProgressVO[AchievementConfig.ACHIEVEMENTS.Length];
            for (int i = 0; i < AchievementConfig.ACHIEVEMENTS.Length; i++)
            {
                var progress = _userEntity.Find(AchievementConfig.ACHIEVEMENTS[i].ToInt32());
                progresses[i] = progress.type.ToAchievementType() switch
                {
                    AchievementType.Play => new(progress.type, progress.value + 1),
                    AchievementType.Score => new(progress.type, Mathf.Max(progress.value, _moneyEntity.value)),
                    AchievementType.Floor => new(progress.type, Mathf.Max(progress.value, _floorEntity.value)),
                    AchievementType.Treasure => new(progress.type, Mathf.Max(progress.value, _treasureEntity.value)),
                    AchievementType.Clear => new(progress.type, progress.value + (isClear ? 1 : 0)),
                    _ => throw new QuitExceptionVO(ExceptionConfig.INVALID_ACHIEVEMENT),
                };
            }

            _userEntity.UpdateProgress(progresses);
            return _playFabRepository.UpdateProgressesAsync(_userEntity.value.playFabUser.progresses, token);
        }

        public UniTask SendScoreAsync(CancellationToken token)
        {
            return _playFabRepository.UpdatePlayerScoreAsync(_moneyEntity.value, token);
        }
    }
}