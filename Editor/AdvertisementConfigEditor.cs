using UnityEditor;
using UnityEngine;

namespace Exsom.Advertisement.Editor
{
    [CustomEditor(typeof(AdvertisementConfig))]
    public class AdvertisementConfigEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            AdvertisementConfig config = (target as AdvertisementConfig);

            serializedObject.Update();

            EditorGUI.BeginChangeCheck();
            DrawAdvertisementInspector(config);

            if (EditorGUI.EndChangeCheck())
                EditorUtility.SetDirty(config);

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawAdvertisementInspector(AdvertisementConfig config)
        {
            using (new EditorGUILayout.VerticalScope("box"))
            {
                GUILayout.Label("General settings", GetTitleStyle(), GUILayout.ExpandWidth(true));
                config.AutoInitialize = EditorGUILayout.Toggle("Auto initialize", config.AutoInitialize);

                EditorGUI.BeginChangeCheck();
                AdvertisingSourceType tempAdvertisingSourceType = config.AdvertisingSourceType;
                config.AdvertisingSourceType = (AdvertisingSourceType)EditorGUILayout.EnumPopup("Advertising source", config.AdvertisingSourceType); ;
                if (EditorGUI.EndChangeCheck())
                {
                    var newDefine = AdvertisementConfig.GetNetworkDefine(config.AdvertisingSourceType);
                    if (!string.IsNullOrEmpty(newDefine))
                        ScriptingDefinesManager.AddDefine(newDefine, ScriptingDefinesManager.GetBuildTargetGroup());

                    var oldDefine = AdvertisementConfig.GetNetworkDefine(tempAdvertisingSourceType);
                    if (!string.IsNullOrEmpty(oldDefine))
                        ScriptingDefinesManager.RemoveDefine(oldDefine, ScriptingDefinesManager.GetBuildTargetGroup());

                    EditorUtility.SetDirty(config);
                }
                config.AdvertisementDisabledKey = EditorGUILayout.TextField("Advertisement Disabled Key", config.AdvertisementDisabledKey);
                config.SuccessfulRewardResetInterstitial = EditorGUILayout.Toggle("Successful reward reset interstitial", config.SuccessfulRewardResetInterstitial);

                EditorGUILayout.Space(5);
                GUILayout.Label("Age settings", GetTitleStyle(), GUILayout.ExpandWidth(true));
                config.MaxChildrenAge = EditorGUILayout.IntField("Max Children Age", config.MaxChildrenAge);
                config.DefaultUserAge = EditorGUILayout.IntField("Default User Age", config.DefaultUserAge);
            }
        }

        private GUIStyle GetTitleStyle()
        {
            return new GUIStyle(EditorStyles.label)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 14
            };
        }
    }
}
