using GameOff2026.Boot.Application;
using GameOff2026.Common.Application;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Boot.Application
{
    [TestFixture]
    public sealed class BootModalTransitionVOTests
    {
        [Test]
        public void Constructor_ValidValues_RetainsTypeAndTransition()
        {
            var transition = new TransitionVO(Fade.In, 0.25f);

            var vo = new BootModalTransitionVO(BootModalType.Name, transition);

            Assert.AreEqual(BootModalType.Name, vo.type);
            Assert.AreSame(transition, vo.transition);
        }

        [Test]
        public void Constructor_NoneType_Throws()
        {
            var transition = new TransitionVO(Fade.In, 0.25f);

            Assert.Throws<QuitExceptionVO>(() => new BootModalTransitionVO(BootModalType.None, transition));
        }

        [Test]
        public void Create_TypeFadeAndDuration_CreatesTransition()
        {
            var vo = BootModalTransitionVO.Create(BootModalType.Name, Fade.Out, 0.5f);

            Assert.AreEqual(BootModalType.Name, vo.type);
            Assert.AreEqual(Fade.Out, vo.transition.fade);
            Assert.AreEqual(0.5f, vo.transition.duration);
        }

        [Test]
        public void Create_BootModalAndDuration_CreatesTransitionFromModal()
        {
            var modal = new BootModalVO(BootModalType.Name, Fade.In);

            var vo = BootModalTransitionVO.Create(modal, 0.75f);

            Assert.AreEqual(BootModalType.Name, vo.type);
            Assert.AreEqual(Fade.In, vo.transition.fade);
            Assert.AreEqual(0.75f, vo.transition.duration);
        }
    }
}

