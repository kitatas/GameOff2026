using GameOff2026.Common.Application;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Common.Application
{
    [TestFixture]
    public sealed class PlayFabUserVOTests
    {
        [Test]
        public void CreateDummy_NoArguments_CreatesEmptyUser()
        {
            var vo = PlayFabUserVO.CreateDummy();

            Assert.AreEqual(string.Empty, vo.playFabId);
            Assert.AreEqual(string.Empty, vo.entityId);
            Assert.IsFalse(vo.isNewly);
            Assert.AreEqual(string.Empty, vo.displayName.value);
            Assert.IsEmpty(vo.progresses);
        }

        [Test]
        public void UpdateDisplayName_ValidName_PreservesOtherValues()
        {
            var original = new PlayFabUserVO("playfab", "entity", true,
                new UserDisplayNameVO("OldName"), new[] { new ProgressVO(1, 3) });
            var newName = new UserDisplayNameVO("NewName");

            var vo = PlayFabUserVO.UpdateDisplayName(original, newName);

            Assert.AreEqual(original.playFabId, vo.playFabId);
            Assert.AreEqual(original.entityId, vo.entityId);
            Assert.AreEqual(original.isNewly, vo.isNewly);
            Assert.AreSame(newName, vo.displayName);
            Assert.AreSame(original.progresses, vo.progresses);
        }

        [Test]
        public void UpdateProgresses_ValidProgresses_PreservesOtherValues()
        {
            var original = new PlayFabUserVO("playfab", "entity", false,
                new UserDisplayNameVO("Player"), new[] { new ProgressVO(1, 1) });
            var newProgresses = new[] { new ProgressVO(1, 5) };

            var vo = PlayFabUserVO.UpdateProgresses(original, newProgresses);

            Assert.AreEqual(original.playFabId, vo.playFabId);
            Assert.AreEqual(original.entityId, vo.entityId);
            Assert.AreEqual(original.isNewly, vo.isNewly);
            Assert.AreSame(original.displayName, vo.displayName);
            Assert.AreSame(newProgresses, vo.progresses);
        }
    }
}

