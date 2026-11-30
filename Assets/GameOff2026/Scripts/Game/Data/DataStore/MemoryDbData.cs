using GameOff2026.Common.Application;
using GameOff2026.Common.Data.DataStore;

namespace GameOff2026.Game.Data.DataStore
{
    public sealed class MemoryDbData
    {
        public readonly MemoryDatabase memoryDatabase;

        public MemoryDbData(MemoryDatabase memoryDatabase, PlayFabTitleData playFabTitleData)
        {
            var immutableBuilder = memoryDatabase.ToImmutableBuilder();
            immutableBuilder.ReplaceAll(playFabTitleData.Deserialize<AchievementMaster>(PlayFabConfig.ACHIEVEMENT_KEY));

            this.memoryDatabase = immutableBuilder.Build();
        }
    }
}