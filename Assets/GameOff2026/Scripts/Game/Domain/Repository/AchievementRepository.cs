using System.Collections.Generic;
using System.Linq;
using GameOff2026.Game.Application;
using GameOff2026.Game.Data.DataStore;
using GameOff2026.Game.Data.DataStore.Tables;

namespace GameOff2026.Game.Domain.Repository
{
    public sealed class AchievementRepository
    {
        private readonly AchievementMasterTable _achievementMasterTable;

        public AchievementRepository(MemoryDbData memoryDatabase)
        {
            _achievementMasterTable = memoryDatabase.memoryDatabase.AchievementMasterTable;
        }

        public IEnumerable<AchievementVO> GetAll()
        {
            return _achievementMasterTable.All
                .Select(x => x.ToVO());
        }
    }
}