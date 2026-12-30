using PlatformServices.Core;
using UnityEngine;

namespace PlatformServices.Firebase
{
    /// <summary>
    /// Registers the FirebaseApp service; discovered by the core through its installer registry.
    /// Each Firebase module has its own installer (orders 110-140) that runs after this one.
    /// </summary>
    internal sealed class FirebasePlatformFeatureInstaller : IPlatformFeatureInstaller
    {
        public int Order => 100;

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Register()
        {
            PlatformFeatureInstallerRegistry.Register(new FirebasePlatformFeatureInstaller());
        }

        public void Install(IPlatformService platform, PlatformServiceOptions options)
        {
            platform.RegisterFeature(new FirebaseService());
        }
    }
}
