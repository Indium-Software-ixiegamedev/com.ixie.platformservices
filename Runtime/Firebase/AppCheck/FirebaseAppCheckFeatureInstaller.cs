using PlatformServices.Core;
using PlatformServices.Firebase;
using UnityEngine;

namespace PlatformServices.AppCheck
{
    /// <summary>Registers Firebase App Check; discovered by the core through its installer registry.</summary>
    internal sealed class FirebaseAppCheckFeatureInstaller : IPlatformFeatureInstaller
    {
        private const string DefaultAndroidAppCheckProvider = "Firebase.AppCheck.PlayIntegrityProviderFactory, Firebase.AppCheck";
        private const string DefaultIosAppCheckProvider = "Firebase.AppCheck.AppAttestProviderFactory, Firebase.AppCheck";

        public int Order => 110;

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Register()
        {
            PlatformFeatureInstallerRegistry.Register(new FirebaseAppCheckFeatureInstaller());
        }

        public void Install(IPlatformService platform, PlatformServiceOptions options)
        {
            if (!options.EnableIntegrityCheck)
                return;

            platform.RegisterFeature(new FirebaseAppCheckService(
                platform.GetFeature<IFirebaseService>(),
                CreateAppCheckProviderConfigurator(options.AppCheckConfiguration),
                options.AppCheckConfiguration));
        }

        private static IAppCheckProviderConfigurator CreateAppCheckProviderConfigurator(AppCheckConfiguration configuration)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return new ReflectionFirebaseAppCheckProviderConfigurator(
                configuration.AndroidProviderFactoryTypeName ?? DefaultAndroidAppCheckProvider);
#elif UNITY_IOS && !UNITY_EDITOR
            return new ReflectionFirebaseAppCheckProviderConfigurator(
                configuration.IosProviderFactoryTypeName ?? DefaultIosAppCheckProvider);
#else
            return new UnavailableAppCheckProviderConfigurator();
#endif
        }
    }
}
