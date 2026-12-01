using GameOff2026.Game.Application;
using GameOff2026.Game.Data.DataStore;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Game.Data.DataStore
{
    [TestFixture]
    public sealed class AchievementMasterTests
    {
        [Test]
        public void ToVO_AllValues_MapsMatchingValueObject()
        {
            var master = new AchievementMaster(5, 4, 100);

            var vo = master.ToVO();

            Assert.AreEqual(AchievementType.Clear, vo.type);
            Assert.AreEqual(AchievementRankType.Gold, vo.rank);
            Assert.AreEqual(100, vo.value);
        }
    }
}

