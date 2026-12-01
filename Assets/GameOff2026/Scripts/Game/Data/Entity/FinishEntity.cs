using GameOff2026.Common.Data.Entity;
using GameOff2026.Game.Application;

namespace GameOff2026.Game.Data.Entity
{
    public sealed class FinishEntity : BaseEntity<FinishType>
    {
        public void Reset() => Set(FinishType.None);
    }
}