using GameOff2026.Boot.Application;
using GameOff2026.Boot.Data.Entity;
using GameOff2026.Common.Application;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Boot.Data.Entity
{
    [TestFixture]
    public sealed class BootModalEntityTests
    {
        [Test]
        public void Constructor_NoValue_ValueIsNull()
        {
            var entity = new BootModalEntity();

            Assert.IsNull(entity.value);
        }

        [Test]
        public void Set_ValidTransition_StoresValue()
        {
            var entity = new BootModalEntity();
            var transition = BootModalTransitionVO.Create(BootModalType.Name, Fade.In, 0.25f);

            entity.Set(transition);

            Assert.AreSame(transition, entity.value);
        }
    }
}

