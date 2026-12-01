#if !UNITY_EDITOR
using GameOff2026.Game.Data.DataStore;
using MessagePack;
using MessagePack.Resolvers;
using UnityEngine;

namespace GameOff2026.Game.Installer
{
    public sealed class MessagePackInitializer
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            StaticCompositeResolver.Instance.Register(new[]
            {
                MasterMemoryResolver.Instance,
                StandardResolver.Instance,
            });

            MessagePackSerializer.DefaultOptions =
                MessagePackSerializerOptions.Standard.WithResolver(StaticCompositeResolver.Instance);
        }
    }
}
#endif