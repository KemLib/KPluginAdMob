using UnityEngine;

namespace KPlugin.AdMob
{
    public class AdMobSetting : ScriptableObject
    {
        #region Properties
        public const string RESOURCES_PATH_FOLDER = "KPlugin/AdMob",
            RESOURCES_PATH_FILE = "AdMobSetting";
        private const string RESOURCES_PATH = RESOURCES_PATH_FOLDER + "/" + RESOURCES_PATH_FILE;

        private static AdMobSetting instance;
        public static AdMobSetting Instance
        {
            get
            {
                if (instance == null)
                    instance = Resources.Load<AdMobSetting>(RESOURCES_PATH);
                return instance;
            }
        }

        [SerializeField]
        private AdMobSettingAdId[] appOpenIds,
            bannerIds,
            interstitialIds,
            rewardedIds,
            rewardedInterstitialIds;
        #endregion

        #region Unity Event

        #endregion

        #region Method
        public static string GetAdId(AdMobAdType adType, int index)
        {
            AdMobSetting setting = Instance;
            if (setting == null)
                return string.Empty;
            //
            AdMobSettingAdId settingAdId = setting.Ad_Get(adType, index);
            if (settingAdId == null)
                return string.Empty;
            return settingAdId.AdID ?? string.Empty;
        }
        #endregion

        #region Ad
        public int Ad_Count(AdMobAdType adType)
        {
            AdMobSettingAdId[] ids = Ad_GetArray(adType);
            return ids == null ? 0 : ids.Length;
        }
        public AdMobSettingAdId Ad_Get(AdMobAdType adType, int index)
        {
            AdMobSettingAdId[] ids = Ad_GetArray(adType);
            if (ids == null || index < 0 || index >= ids.Length)
                return null;
            return ids[index];
        }
        private AdMobSettingAdId[] Ad_GetArray(AdMobAdType adType)
        {
            switch (adType)
            {
                case AdMobAdType.AppOpen:
                    return appOpenIds;
                case AdMobAdType.Banner:
                    return bannerIds;
                case AdMobAdType.Interstitial:
                    return interstitialIds;
                case AdMobAdType.Rewarded:
                    return rewardedIds;
                default:
                    return null;
            }
        }
        #endregion
    }
}
