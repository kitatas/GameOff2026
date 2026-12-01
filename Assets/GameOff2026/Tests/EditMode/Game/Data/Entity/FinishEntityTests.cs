using GameOff2026.Game.Application;
using GameOff2026.Game.Data.Entity;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Game.Data.Entity
{
    [TestFixture]
    public sealed class FinishEntityTests
    {
        [Test]
        public void Reset_AfterClearResult_SetsFinishTypeNone()
        {
            var entity = new FinishEntity();
            entity.Set(FinishType.Clear);

            entity.Reset();

            Assert.AreEqual(FinishType.None, entity.value);
        }
    }
}

