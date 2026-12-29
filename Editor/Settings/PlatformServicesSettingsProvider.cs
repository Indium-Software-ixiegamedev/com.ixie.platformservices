using UnityEditor;
using UnityEngine;

namespace PlatformServices.EditorSupport
{
    internal static class PlatformServicesSettingsProvider
    {
        [SettingsProvider]
        public static SettingsProvider Create()
        {
            return new SettingsProvider("Project/Ixie Platform Services", SettingsScope.Project)
            {
                label = "Ixie Platform Services",
                keywords = new[] { "ixie", "platform", "services", "firebase", "authentication", "firestore", "functions", "app check", "iap", "purchasing" },
                guiHandler = _ => Draw()
            };
        }

        private static void Draw()
        {
            EditorGUILayout.Space();
            DrawFirebase();
            EditorGUILayout.Space();
            DrawIap();
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox("Changing these options updates the scripting define symbols, saves them to ProjectSettings/IxiePlatformServices.json (commit this file to share them with the team), and triggers a script recompile.", MessageType.None);
        }

        private static void DrawFirebase()
        {
            EditorGUILayout.LabelField("Firebase", EditorStyles.boldLabel);
            DrawToggle("Enable Firebase (FirebaseApp)", PlatformServicesDefines.FirebaseEnabled, "Requires FirebaseApp, which every Firebase package includes.");

            EditorGUI.indentLevel++;
            using (new EditorGUI.DisabledScope(!PlatformServicesDefines.IsDefined(PlatformServicesDefines.FirebaseEnabled)))
            {
                DrawToggle("Authentication", PlatformServicesDefines.FirebaseAuthEnabled, "Requires FirebaseAuth.unitypackage.");
                DrawToggle("Cloud Firestore (cloud save)", PlatformServicesDefines.FirebaseFirestoreEnabled, "Requires FirebaseFirestore.unitypackage.");
                DrawToggle("Cloud Functions (IAP receipt validator)", PlatformServicesDefines.FirebaseFunctionsEnabled, "Requires FirebaseFunctions.unitypackage.");
                DrawToggle("App Check", PlatformServicesDefines.FirebaseAppCheckEnabled, "Device builds require FirebaseAppCheck.unitypackage.");
            }
            EditorGUI.indentLevel--;
        }

        private static void DrawIap()
        {
            EditorGUILayout.LabelField("In-App Purchasing", EditorStyles.boldLabel);

            DrawToggle("Enable IAP platform service", PlatformServicesDefines.IapEnabled);

            if (!PlatformServicesDefines.IsDefined(PlatformServicesDefines.IapEnabled))
                return;

            if (!IsFirebaseModuleEnabled(PlatformServicesDefines.FirebaseAuthEnabled))
                EditorGUILayout.HelpBox("IAP needs an IAuthService. Enable Firebase Authentication, or register your own through a custom installer with an Order below 200.", MessageType.Info);

            if (!IsFirebaseModuleEnabled(PlatformServicesDefines.FirebaseFunctionsEnabled))
                EditorGUILayout.HelpBox("Firebase Cloud Functions is not enabled, so IAP has no default receipt validator. Override PlatformService.CreateReceiptValidator() to supply your own IReceiptValidator.", MessageType.Info);
            else if (!IsFirebaseModuleEnabled(PlatformServicesDefines.FirebaseAppCheckEnabled))
                EditorGUILayout.HelpBox("App Check is disabled. An IAP backend that enforces App Check will reject every call.", MessageType.Warning);
        }

        private static bool IsFirebaseModuleEnabled(string moduleDefine)
        {
            return PlatformServicesDefines.IsDefined(PlatformServicesDefines.FirebaseEnabled) && PlatformServicesDefines.IsDefined(moduleDefine);
        }

        private static void DrawToggle(string label, string define, string requirement = null)
        {
            bool current = PlatformServicesDefines.IsDefined(define);
            string tooltip = "Defines " + define + (requirement == null ? string.Empty : ". " + requirement);
            EditorGUI.BeginChangeCheck();
            bool next = EditorGUILayout.ToggleLeft(new GUIContent(label, tooltip), current);
            if (EditorGUI.EndChangeCheck())
            {
                PlatformServicesDefines.SetDefined(define, next);
                PlatformServicesSettingsStore.SaveCurrent();
            }
        }
    }
}
