using PlatformServices.Core;
using UnityEngine;

namespace PlatformServices.Firebase
{
    /// <summary>Registers Firestore cloud save; discovered by the core through its installer registry.</summary>
    internal sealed class FirebaseFirestoreFeatureInstaller : IPlatformFeatureInstaller
    {
        public int Order => 130;

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Register()
        {
            PlatformFeatureInstallerRegistry.Register(new FirebaseFirestoreFeatureInstaller());
        }

        public void Install(IPlatformService platform, PlatformServiceOptions options)
        {
            platform.RegisterFeature(new FirestoreCloudSaveService(platform.GetFeature<IFirebaseService>()));
        }
    }
}
