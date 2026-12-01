using GameOff2026.Common.Application;
using GameOff2026.Game.Application;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Game.Application
{
    [TestFixture]
    public sealed class AchievementVOTests
    {
        [Test]
        public void Constructor_ValidTypeAndRank_RetainsValues()
        {
            var actual = new AchievementVO((int)AchievementType.Score, (int)AchievementRankType.Gold, 100);

            Assert.AreEqual(AchievementType.Score, actual.type);
            Assert.AreEqual(AchievementRankType.Gold, actual.rank);
            Assert.AreEqual(100, actual.value);
        }

        [Test]
        public void Constructor_InvalidType_ThrowsQuitException()
        {
            Assert.Throws<QuitExceptionVO>(() =>
            {
                _ = new AchievementVO(99, (int)AchievementRankType.Normal, 1);
            });
        }

        [Test]
        public void Constructor_InvalidRank_ThrowsQuitException()
        {
            Assert.Throws<QuitExceptionVO>(() =>
            {
                _ = new AchievementVO((int)AchievementType.Play, 99, 1);
            });
        }
    }
}
