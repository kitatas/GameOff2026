using GameOff2026.Common.Application;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Common.Application
{
    [TestFixture]
    public sealed class UserVOTests
    {
        [Test]
        public void Constructor_LocalUserAndPlayFabUser_KeepsBothUsers()
        {
            var localUser = new LocalUserVO("user-002");
            var playFabUser = PlayFabUserVO.CreateDummy();

            var vo = new UserVO(localUser, playFabUser);

            Assert.AreSame(localUser, vo.localUser);
            Assert.AreSame(playFabUser, vo.playFabUser);
        }

        [Test]
        public void Constructor_NullUsers_KeepsNullValues()
        {
            var vo = new UserVO(null, null);

            Assert.IsNull(vo.localUser);
            Assert.IsNull(vo.playFabUser);
        }
    }
}
