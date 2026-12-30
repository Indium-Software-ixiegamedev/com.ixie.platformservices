using PlatformServices.Core;
using UnityEngine;

namespace PlatformServices.Firebase
{
    /// <summary>Registers Firebase Authentication; discovered by the core through its installer registry.</summary>
    internal sealed class FirebaseAuthFeatureInstaller : IPlatformFeatureInstaller
    {
        public int Order => 120;

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Register()
        {
            PlatformFeatureInstallerRegistry.Register(new FirebaseAuthFeatureInstaller());
        }

        public void Install(IPlatformService platform, PlatformServiceOptions options)
        {
            platform.RegisterFeature(new FirebaseAuthService(platform.GetFeature<IFirebaseService>(),
                new GoogleAccountAuthProviderAdapter(options.GoogleWebClientId),
                //new GooglePlayGamesAuthProviderAdapter(),
                new AppleAuthProviderAdapter()));
        }
    }
}
