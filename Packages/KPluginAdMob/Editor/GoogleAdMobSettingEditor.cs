using KTool.FileIo;
using UnityEditor;
using UnityEngine;

namespace KPlugin.AdMob.Editor
{
    public class GoogleAdMobSettingEditor
    {
        #region Properties
        private const string ASSET_GOOGLE_ADMOB_SETTING_FOLDER_NAME = "Assets/GoogleMobileAds/Resources",
            ASSET_GOOGLE_ADMOB_SETTING_FILE_NAME = "GoogleMobileAdsSettings";
        private const string ASSET_GOOGLE_ADMOB_SETTING_PATH = ASSET_GOOGLE_ADMOB_SETTING_FOLDER_NAME + "/" + ASSET_GOOGLE_ADMOB_SETTING_FILE_NAME + ".asset";
        private const string DEFAULT_ANDROID_APP_ID = "ca-app-pub-3940256099942544~3347511713",
            DEFAULT_IOS_APP_ID = "ca-app-pub-3940256099942544~1458002511";

        private SerializedObject serializedGoogleAdMob;
        private SerializedProperty propertyAdMobAndroidAppId,
            propertyAdMobIOSAppId,
            propertyEnableKotlinXCoroutinesPackagingOption,
            propertyDisableOptimizeInitialization,
            propertyDisableOptimizeAdLoading,
            propertyUserTrackingUsageDescription,
            propertyUserLanguage;
        private bool isShowProperty;
        #endregion

        #region Construction
        public GoogleAdMobSettingEditor()
        {
            SettingObject_Load();
        }
        #endregion

        #region Unity Event
        public void OnInspectorGUI()
        {
            GUILayout.BeginVertical("GoogleAd Mob Setting", "window");
            if (serializedGoogleAdMob == null)
            {
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Create Setting"))
                {
                    SettingObject_Create();
                    SettingObject_Load();
                }
                GUILayout.EndHorizontal();
            }
            else
                OnGUI_SerializedGoogleAdMob();
            GUILayout.EndVertical();
        }
        private void OnGUI_SerializedGoogleAdMob()
        {
            if (isShowProperty)
            {
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Hide Setting"))
                {
                    isShowProperty = false;
                }
                GUILayout.EndHorizontal();
                //
                if (!isShowProperty)
                    return;
                OnGUI_PropertyGoogleAdMob();
            }
            else
            {
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Show Setting"))
                {
                    isShowProperty = true;
                }
                GUILayout.EndHorizontal();
            }
        }
        private void OnGUI_PropertyGoogleAdMob()
        {
            serializedGoogleAdMob.Update();
            //
            GUILayout.BeginHorizontal();
            if (propertyAdMobAndroidAppId != null)
                EditorGUILayout.PropertyField(propertyAdMobAndroidAppId, new GUIContent("Android App Id"));
            if (GUILayout.Button("Default ID") && propertyAdMobAndroidAppId != null)
                propertyAdMobAndroidAppId.stringValue = DEFAULT_ANDROID_APP_ID;
            GUILayout.EndHorizontal();
            //
            GUILayout.BeginHorizontal();
            if (propertyAdMobIOSAppId != null)
                EditorGUILayout.PropertyField(propertyAdMobIOSAppId, new GUIContent("IOS App Id"));
            if (GUILayout.Button("Default ID") && propertyAdMobIOSAppId != null)
                propertyAdMobIOSAppId.stringValue = DEFAULT_IOS_APP_ID;
            GUILayout.EndHorizontal();
            //
            if (propertyEnableKotlinXCoroutinesPackagingOption != null)
                EditorGUILayout.PropertyField(propertyEnableKotlinXCoroutinesPackagingOption, new GUIContent("Enable KotlinX Coroutines Packaging Option"));
            if (propertyDisableOptimizeInitialization != null)
                EditorGUILayout.PropertyField(propertyDisableOptimizeInitialization, new GUIContent("Disable Optimize Initialization"));
            if (propertyDisableOptimizeAdLoading != null)
                EditorGUILayout.PropertyField(propertyDisableOptimizeAdLoading, new GUIContent("Disable Optimize Ad Loading"));
            if (propertyUserTrackingUsageDescription != null)
                EditorGUILayout.PropertyField(propertyUserTrackingUsageDescription, new GUIContent("User Tracking Usage Description"));
            EditorGUI.BeginDisabledGroup(true);
            if (propertyUserLanguage != null)
                EditorGUILayout.PropertyField(propertyUserLanguage, new GUIContent("User Language"));
            EditorGUI.EndDisabledGroup();
            //
            serializedGoogleAdMob.ApplyModifiedProperties();
        }
        #endregion

        #region Method
        private void SettingObject_Load()
        {
            ScriptableObject scriptable = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ASSET_GOOGLE_ADMOB_SETTING_PATH);
            if (scriptable == null)
            {
                serializedGoogleAdMob = null;
                propertyAdMobAndroidAppId = null;
                propertyAdMobIOSAppId = null;
                propertyUserLanguage = null;
                propertyEnableKotlinXCoroutinesPackagingOption = null;
                propertyDisableOptimizeInitialization = null;
                propertyDisableOptimizeAdLoading = null;
                propertyUserTrackingUsageDescription = null;
                return;
            }
            serializedGoogleAdMob = new SerializedObject(scriptable);
            propertyAdMobAndroidAppId = serializedGoogleAdMob.FindProperty("adMobAndroidAppId");
            propertyAdMobIOSAppId = serializedGoogleAdMob.FindProperty("adMobIOSAppId");
            propertyEnableKotlinXCoroutinesPackagingOption = serializedGoogleAdMob.FindProperty("enableKotlinXCoroutinesPackagingOption");
            propertyDisableOptimizeInitialization = serializedGoogleAdMob.FindProperty("disableOptimizeInitialization");
            propertyDisableOptimizeAdLoading = serializedGoogleAdMob.FindProperty("disableOptimizeAdLoading");
            propertyUserTrackingUsageDescription = serializedGoogleAdMob.FindProperty("userTrackingUsageDescription");
            propertyUserLanguage = serializedGoogleAdMob.FindProperty("userLanguage");
        }
        private void SettingObject_Create()
        {
            if (!AssetFinder.Exists(ASSET_GOOGLE_ADMOB_SETTING_FOLDER_NAME))
            {
                AssetFinder.CreateFolder(ASSET_GOOGLE_ADMOB_SETTING_FOLDER_NAME);
                AssetDatabase.Refresh();
            }
            ScriptableObject scriptable = ScriptableObject.CreateInstance("GoogleMobileAdsSettings");
            if (scriptable == null)
            {
                Debug.LogError("Cannot create GoogleMobileAdsSettings.");
                return;
            }
            AssetDatabase.CreateAsset(scriptable, ASSET_GOOGLE_ADMOB_SETTING_PATH);
        }
        #endregion
    }
}
