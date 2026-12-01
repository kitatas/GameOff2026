using GameOff2026.Boot.Application;
using GameOff2026.Common.Application;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Boot.Application
{
    [TestFixture]
    public sealed class BootModalVOTests
    {
        [Test]
        public void Constructor_NoneType_ThrowsInvalidBootModalException()
        {
            Assert.Throws<QuitExceptionVO>(() => new BootModalVO(BootModalType.None, Fade.In));
        }

        [Test]
        public void CreateValidModalWithType_RetainsTransitionValues()
        {
            var actual = BootModalTransitionVO.Create(BootModalType.Name, Fade.Out, 0.25f);

            Assert.AreEqual(BootModalType.Name, actual.type);
            Assert.AreEqual(Fade.Out, actual.transition.fade);
            Assert.AreEqual(0.25f, actual.transition.duration);
        }

        [Test]
        public void CreateValidModalWithModal_ReusesModalFade()
        {
            var modal = new BootModalVO(BootModalType.Name, Fade.InOut);

            var actual = BootModalTransitionVO.Create(modal, 0.5f);

            Assert.AreEqual(BootModalType.Name, actual.type);
            Assert.AreEqual(Fade.InOut, actual.transition.fade);
            Assert.AreEqual(0.5f, actual.transition.duration);
        }
    }
}

