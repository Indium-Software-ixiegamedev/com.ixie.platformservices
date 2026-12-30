using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace PlatformServices.EditorSupport
{
    /// <summary>
    /// Persists the Firebase/IAP enable toggles in a version-controlled file and re-applies them to the
    /// scripting defines whenever the file changes (for example after a git pull).
    /// </summary>
    [InitializeOnLoad]
    internal static class PlatformServicesSettingsStore
    {
        private const string FileName = "IxiePlatformServices.json";
        private const string AppliedStampKey = "PlatformServices.SettingsStore.AppliedStamp";

        [Serializable]
        private sealed class SettingsData
        {
            public bool firebaseEnabled;
            public bool firebaseAuthEnabled;
            public bool firebaseFirestoreEnabled;
            public bool firebaseFunctionsEnabled;
            public bool firebaseAppCheckEnabled;
            public bool iapEnabled;
        }

        static PlatformServicesSettingsStore()
        {
            EditorApplication.delayCall += () => ApplyFromFile(force: true);
            EditorApplication.focusChanged += focused =>
            {
                if (focused)
                    ApplyFromFile(force: false);
            };
        }

        private static string FilePath => Path.Combine(Path.GetDirectoryName(Application.dataPath), "ProjectSettings", FileName);

        /// <summary>Writes the current toggle state to the shared settings file when it differs from what is saved.</summary>
        public static void SaveCurrent()
        {
            SettingsData current = new SettingsData
            {
                firebaseEnabled = PlatformServicesDefines.IsDefined(PlatformServicesDefines.FirebaseEnabled),
                firebaseAuthEnabled = PlatformServicesDefines.IsDefined(PlatformServicesDefines.FirebaseAuthEnabled),
                firebaseFirestoreEnabled = PlatformServicesDefines.IsDefined(PlatformServicesDefines.FirebaseFirestoreEnabled),
                firebaseFunctionsEnabled = PlatformServicesDefines.IsDefined(PlatformServicesDefines.FirebaseFunctionsEnabled),
                firebaseAppCheckEnabled = PlatformServicesDefines.IsDefined(PlatformServicesDefines.FirebaseAppCheckEnabled),
                iapEnabled = PlatformServicesDefines.IsDefined(PlatformServicesDefines.IapEnabled)
            };

            string json = JsonUtility.ToJson(current, true);
            if (File.Exists(FilePath) && File.ReadAllText(FilePath) == json)
                return;

            File.WriteAllText(FilePath, json);
            RememberApplied();
        }

        private static void ApplyFromFile(bool force)
        {
            if (!File.Exists(FilePath))
            {
                SaveCurrent();
                return;
            }

            if (!force && SessionState.GetString(AppliedStampKey, string.Empty) == CurrentStamp())
                return;

            string json;
            SettingsData saved;
            try
            {
                json = File.ReadAllText(FilePath);
                saved = JsonUtility.FromJson<SettingsData>(json);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[PlatformServices] Could not read " + FileName + ": " + exception.Message);
                return;
            }

            if (saved == null)
                return;

            // Before the per-module toggles existed, the Firebase toggle enabled every module.
            bool isLegacyFile = !json.Contains(nameof(SettingsData.firebaseAuthEnabled));
            if (isLegacyFile && saved.firebaseEnabled)
            {
                saved.firebaseAuthEnabled = true;
                saved.firebaseFirestoreEnabled = true;
                saved.firebaseFunctionsEnabled = true;
                saved.firebaseAppCheckEnabled = true;
            }

            PlatformServicesDefines.SetDefined(PlatformServicesDefines.FirebaseEnabled, saved.firebaseEnabled);
            PlatformServicesDefines.SetDefined(PlatformServicesDefines.FirebaseAuthEnabled, saved.firebaseAuthEnabled);
            PlatformServicesDefines.SetDefined(PlatformServicesDefines.FirebaseFirestoreEnabled, saved.firebaseFirestoreEnabled);
            PlatformServicesDefines.SetDefined(PlatformServicesDefines.FirebaseFunctionsEnabled, saved.firebaseFunctionsEnabled);
            PlatformServicesDefines.SetDefined(PlatformServicesDefines.FirebaseAppCheckEnabled, saved.firebaseAppCheckEnabled);
            PlatformServicesDefines.SetDefined(PlatformServicesDefines.IapEnabled, saved.iapEnabled);
            RememberApplied();

            if (isLegacyFile)
                SaveCurrent();
        }

        private static void RememberApplied()
        {
            SessionState.SetString(AppliedStampKey, CurrentStamp());
        }

        private static string CurrentStamp()
        {
            return File.Exists(FilePath) ? File.GetLastWriteTimeUtc(FilePath).Ticks.ToString() : string.Empty;
        }
    }
}
