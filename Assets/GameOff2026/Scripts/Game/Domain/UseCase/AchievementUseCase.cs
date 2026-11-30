using System.Collections.Generic;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using FastEnumUtility;
using GameOff2026.Common.Application;
using GameOff2026.Common.Data.Entity;
using GameOff2026.Common.Domain.Repository;
using GameOff2026.Game.Application;
using GameOff2026.Game.Domain.Ports;
using GameOff2026.Game.Domain.Repository;
using MessagePipe;

namespace GameOff2026.Game.Domain.UseCase
{
    public sealed class AchievementUseCase
    {
        private readonly UserEntity _userEntity;
        private readonly AchievementPorts _achievementPorts;
        private readonly AchievementRepository _achievementRepository;
        private readonly LocaleRepository _localeRepository;

        public AchievementUseCase(UserEntity userEntity, AchievementPorts achievementPorts,
            AchievementRepository achievementRepository, LocaleRepository localeRepository)
        {
            _userEntity = userEntity;
            _achievementPorts = achievementPorts;
            _achievementRepository = achievementRepository;
            _localeRepository = localeRepository;
        }

        public IAsyncSubscriber<IEnumerable<AchievementContentVO>> achievementContents =>
            _achievementPorts.achievementContentsSubscriber;

        public UniTask PublishAchievementContentsAsync(CancellationToken token)
        {
            var vos = new List<AchievementContentVO>();
            foreach (var achievement in _achievementRepository.GetAll())
            {
                var progress = _userEntity.Find(achievement.type.ToInt32());
                var isAchieve = achievement.value <= progress.value;
                var content = GetContent(achievement);
                vos.Add(new AchievementContentVO(achievement, isAchieve, content));
            }

            return _achievementPorts.PublishAchievementContentsAsync(vos, token);
        }

        private string GetContent(AchievementVO achievement)
        {
            var key = ZString.Format(LocaleConfig.ACHIEVEMENT_CONTENT_KEY, achievement.type);
            return ZString.Format(_localeRepository.Get(key), achievement.value);
        }
    }
}