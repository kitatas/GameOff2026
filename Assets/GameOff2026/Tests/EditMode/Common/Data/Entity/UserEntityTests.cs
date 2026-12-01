using GameOff2026.Common.Application;
using GameOff2026.Common.Data.Entity;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Common.Data.Entity
{
    [TestFixture]
    public sealed class UserEntityTests
    {
        [Test]
        public void SetDisplayName_ValidName_UpdatesDisplayName()
        {
            var entity = CreateEntity();

            entity.SetDisplayName(new UserDisplayNameVO("Player1"));

            Assert.AreEqual("Player1", entity.displayName);
            Assert.IsTrue(entity.isRegistered);
        }

        [Test]
        public void Find_ProgressExists_ReturnsExistingProgress()
        {
            var entity = CreateEntity(new ProgressVO(1, 7));

            var actual = entity.Find(1);

            Assert.AreEqual(7, actual.value);
        }

        [Test]
        public void Find_ProgressMissing_ReturnsZeroProgress()
        {
            var entity = CreateEntity();

            var actual = entity.Find(3);

            Assert.AreEqual(3, actual.type);
            Assert.AreEqual(0, actual.value);
        }

        [Test]
        public void UpdateProgress_ProgressProvided_ReplacesPlayFabProgresses()
        {
            var entity = CreateEntity(new ProgressVO(1, 2));

            entity.UpdateProgress(new[] { new ProgressVO(1, 9) });

            Assert.AreEqual(9, entity.Find(1).value);
        }

        [Test]
        public void IsEqualEntityId_MatchingEntityId_ReturnsTrue()
        {
            var entity = CreateEntity();

            Assert.IsTrue(entity.IsEqualEntityId("entity-001"));
            Assert.IsFalse(entity.IsEqualEntityId("other"));
        }

        private static UserEntity CreateEntity(params ProgressVO[] progresses)
        {
            var localUser = new LocalUserVO("uid-001");
            var playFabUser = new PlayFabUserVO("pf-001", "entity-001", false,
                UserDisplayNameVO.Create(), progresses);
            var entity = new UserEntity();
            entity.Set(new UserVO(localUser, playFabUser));
            return entity;
        }
    }
}