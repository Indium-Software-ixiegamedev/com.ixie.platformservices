using PlatformServices.Core;
using PlatformServices.Iap;
using UnityEngine;

namespace PlatformServices.Firebase
{
    /// <summary>Supplies the Cloud Functions receipt validator; discovered by the core through its installer registry.</summary>
    internal sealed class FirebaseFunctionsFeatureInstaller : IPlatformFeatureInstaller
    {
        public int Order => 140;

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Register()
        {
            PlatformFeatureInstallerRegistry.Register(new FirebaseFunctionsFeatureInstaller());
        }

        public void Install(IPlatformService platform, PlatformServiceOptions options)
        {
            if (options.ReceiptValidator == null)
                options.ReceiptValidator = new FirebaseFunctionReceiptValidator(platform.GetFeature<IFirebaseService>());
        }
    }
}
