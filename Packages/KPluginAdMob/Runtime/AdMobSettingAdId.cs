using UnityEngine;

namespace KPlugin.AdMob
{
    [System.Serializable]
    public class AdMobSettingAdId
    {
        #region Properties
        [SerializeField]
        private string androidId,
            iosId;

        public string AdID
        {
            get
            {
#if UNITY_EDITOR
                if (!string.IsNullOrEmpty(androidId))
                    return androidId;
                if (!string.IsNullOrEmpty(iosId))
                    return iosId;
                return string.Empty;
#elif UNITY_ANDROID
                return androidId ?? string.Empty;
#elif UNITY_IOS
                return iosId ?? string.Empty;
#else
                if (!string.IsNullOrEmpty(androidId))
                    return androidId;
                if (!string.IsNullOrEmpty(iosId))
                    return iosId;
                return string.Empty;
#endif
            }
        }
        #endregion

        #region Method

        #endregion
    }
}
