using GameOff2026.Common.Application;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Common.Application
{
    [TestFixture]
    public sealed class UserDisplayNameVOTests
    {
        [Test]
        public void Constructor_ValidName_KeepsValue()
        {
            var vo = new UserDisplayNameVO("Player");

            Assert.AreEqual("Player", vo.value);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_InvalidName_ThrowsRetryException(string value)
        {
            Assert.Throws<RetryExceptionVO>(() => new UserDisplayNameVO(value));
        }

        [TestCase("ab")]
        [TestCase("abcdefghijkl")]
        public void Constructor_NameOutsideLengthBounds_ThrowsRetryException(string value)
        {
            Assert.Throws<RetryExceptionVO>(() => new UserDisplayNameVO(value));
        }

        [Test]
        public void Create_NoArguments_ReturnsEmptyValue()
        {
            var vo = UserDisplayNameVO.Create();

            Assert.AreEqual(string.Empty, vo.value);
        }
    }
}

