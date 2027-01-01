using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using KTool.Attribute;
using KTool.Init;
using System.Collections.Generic;
using UnityEngine;

namespace KPlugin.AdMob
{
    public class AdMobManager : MonoBehaviour, IIniter
    {
        #region Properties
        public const string ADMOB_SCOURCE = "GoogleAdMob",
            ADMOB_COUNTRY_CODE = "UnknownCountry";
        public const float VALUE_SCALE = 1000000;
        private const string ERROR_GOOGLE_MOBILE_ADS_INIT_FAIL = "Google Mobile Ads initialization failed.",
            ERROR_GOOGLE_MOBILE_ADS_FAILED_TO_GATHER_CONSENT = "Google Mobile Ads failed to gather consent with error: {0}",
            ERROR_GOOGLE_MOBILE_ADS_CONSENT_UPDATED = "Google Mobile Ads consent updated: {0}";

        public static AdMobManager Instance
        {
            get;
            private set;
        }

        [SerializeField]
        private bool initIndispensable;
        [SerializeField]
        private bool tagForUnderAgeOfConsent;
        [SerializeField]
        private List<string> testDeviceIds;
        [SerializeField, GetComponent(GetComponentType.InGameObject_AllChildren, true)]
        private AdMobAppOpen[] adAppOpens;
        [SerializeField, GetComponent(GetComponentType.InGameObject_AllChildren, true)]
        private AdMobBanner[] adBanners;
        [SerializeField, GetComponent(GetComponentType.InGameObject_AllChildren, true)]
        private AdMobInterstitial[] adInterstitials;
        [SerializeField, GetComponent(GetComponentType.InGameObject_AllChildren, true)]
        private AdMobRewarded[] adRewardeds;

        private bool isInit,
            isIniting,
            isInitFailed,
            isConsent;
        private InitTrackingSource initTracking;

        public bool IsInit => isInit;
        public bool IsInitFailed => isInitFailed;
        private bool CanRequestAds => ConsentInformation.CanRequestAds();
        #endregion

        #region Unity Event
        private void OnApplicationQuit()
        {
            if (Instance != null && Instance.GetEntityId() == GetEntityId())
                Ad_ReleaseAndCleanupEditorPlaceholder();
        }
        private void OnDestroy()
        {
            if (Instance != null && Instance.GetEntityId() == GetEntityId())
            {
                Ad_ReleaseAndCleanupEditorPlaceholder();
                Instance = null;
            }
        }
        private void Ad_ReleaseAndCleanupEditorPlaceholder()
        {
#if UNITY_EDITOR
            // GMA placeholder Destroy() recreates AdBehaviour when the helper is already gone.
            // Release native ads first, then remove the helper so scene close stays clean.
            Ad_DestroyAll();
            Ad_CleanupEditorPlaceholder();
#endif
        }
        private void Ad_DestroyAll()
        {
            Ad_DestroyArray(adAppOpens);
            Ad_DestroyArray(adBanners);
            Ad_DestroyArray(adInterstitials);
            Ad_DestroyArray(adRewardeds);
        }
        private static void Ad_DestroyArray(KTool.Advertisement.AdBase[] ads)
        {
            if (ads == null)
                return;
            for (int i = 0; i < ads.Length; i++)
            {
                if (ads[i] != null)
                    ads[i].Destroy();
            }
        }
        private static void Ad_CleanupEditorPlaceholder()
        {
#if UNITY_EDITOR
            GameObject[] objects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            for (int i = 0; i < objects.Length; i++)
            {
                GameObject go = objects[i];
                if (go != null && go.name == "AdBehaviour")
                    Object.DestroyImmediate(go);
            }
#endif
        }
        #endregion

        #region Init
        public IInitTracking InitBegin()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                return AdMob_Init();
            }
            if (Instance.GetEntityId() != GetEntityId())
            {
                Destroy(gameObject);
                if (Instance.isInit)
                    return IInitTracking.Success;
                if (Instance.initTracking != null)
                    return Instance.initTracking;
                if (Instance.isInitFailed)
                    return IInitTracking.Fail;
                return Instance.AdMob_Init();
            }
            //
            if (isInit)
                return IInitTracking.Success;
            if (initTracking != null)
                return initTracking;
            if (isInitFailed)
                return IInitTracking.Fail;
            return AdMob_Init();
        }

        public void InitEnd()
        {

        }
        #endregion

        #region AdMob
        public static bool IsReady()
        {
            return Instance != null && Instance.IsInit;
        }
        public static bool IsInitFinished()
        {
            return Instance != null && (Instance.isInit || Instance.isInitFailed);
        }
        private IInitTracking AdMob_Init()
        {
            if (isInit)
                return IInitTracking.Success;
            if ((isIniting || isConsent) && initTracking != null)
                return initTracking;
            if (isInitFailed)
                return IInitTracking.Fail;
            //
            initTracking = new InitTrackingSource(initIndispensable);
            MobileAds.SetiOSAppPauseOnBackground(true);
            AdMob_RequestTestDevice();
            // Ensures that privacy and consent information is up to date.
            Consent_Init();
            return initTracking;
        }
        private void AdMob_OnInitComplete(InitializationStatus initStatus)
        {
            Utility.ExecuteOnMainThread(() => AdMob_OnInitComplete_MainThread(initStatus));
        }
        private void AdMob_OnInitComplete_MainThread(InitializationStatus initStatus)
        {
            if (this == null)
                return;
            //
            isIniting = false;
            if (initStatus == null)
            {
                Debug.LogError(ERROR_GOOGLE_MOBILE_ADS_INIT_FAIL);
                isInitFailed = true;
                if (initTracking != null)
                    initTracking.CompleteFail(ERROR_GOOGLE_MOBILE_ADS_INIT_FAIL);
                initTracking = null;
                return;
            }
            //
            isInit = true;
            isInitFailed = false;
            if (initTracking != null)
                initTracking.CompleteSuccess();
            initTracking = null;
        }
        private void AdMob_RequestTestDevice()
        {
            if (testDeviceIds == null)
                return;
            List<string> ids = new List<string>();
            foreach (string deviceId in testDeviceIds)
            {
                if (string.IsNullOrEmpty(deviceId))
                    continue;
                ids.Add(deviceId);
            }
            if (ids.Count == 0)
                return;
            //
            RequestConfiguration requestConfiguration = new RequestConfiguration();
            foreach (string deviceId in ids)
                requestConfiguration.TestDeviceIds.Add(deviceId);
            MobileAds.SetRequestConfiguration(requestConfiguration);
        }
        #endregion

        #region AdMod Consent
        private void Consent_Init()
        {
            isConsent = true;
            ConsentRequestParameters requestParameters = new ConsentRequestParameters
            {
                // False means users are not under age.
                TagForUnderAgeOfConsent = tagForUnderAgeOfConsent
            };
            ConsentInformation.Update(requestParameters, Consent_InfoUpdated);
        }
        private void Consent_InfoUpdated(FormError consentError)
        {
            Utility.ExecuteOnMainThread(() => Consent_InfoUpdated_MainThread(consentError));
        }
        private void Consent_InfoUpdated_MainThread(FormError consentError)
        {
            if (this == null)
                return;
            //
            if (consentError == null)
            {
                if (CanRequestAds)
                {
                    Consent_OnComplete(string.Empty);
                }
                else
                {
                    isConsent = false;
                    // If the error is null, the consent information state was updated.
                    // You are now ready to check if a form is available.
                    ConsentForm.LoadAndShowConsentFormIfRequired(Consent_OnDismissed);
                }
            }
            else
            {
                // Handle the error.
                Consent_OnComplete(consentError.Message);
            }
        }
        private void Consent_OnDismissed(FormError formError)
        {
            Utility.ExecuteOnMainThread(() => Consent_OnDismissed_MainThread(formError));
        }
        private void Consent_OnDismissed_MainThread(FormError formError)
        {
            if (this == null)
                return;
            //
            if (formError == null)
            {
                // Consent has been gathered.
                Consent_OnComplete(string.Empty);
            }
            else
            {
                Consent_OnComplete(formError.Message);
            }
        }
        private void Consent_OnComplete(string error)
        {
            isConsent = false;
            //
            string message;
            if (string.IsNullOrEmpty(error))
            {
                message = string.Format(ERROR_GOOGLE_MOBILE_ADS_CONSENT_UPDATED, ConsentInformation.ConsentStatus);
                Debug.Log(message);
            }
            else
            {
                message = string.Format(ERROR_GOOGLE_MOBILE_ADS_FAILED_TO_GATHER_CONSENT, error);
                Debug.LogError(message);
            }
            //
            if (IsInit || isIniting)
                return;
            if (CanRequestAds)
            {
                isIniting = true;
                MobileAds.Initialize(AdMob_OnInitComplete);
            }
            else
            {
                isInitFailed = true;
                if (initTracking != null)
                    initTracking.CompleteFail(string.IsNullOrEmpty(error) ? message : error);
                initTracking = null;
            }
        }
        #endregion

        #region AppOpen
        public int AppOpen_Count()
        {
            return adAppOpens == null ? 0 : adAppOpens.Length;
        }
        public AdMobAppOpen AppOpen_Get(int index)
        {
            if (adAppOpens == null || index < 0 || index >= adAppOpens.Length)
                return null;
            return adAppOpens[index];
        }
        public AdMobAppOpen AppOpen_Get(string adName)
        {
            if (adAppOpens == null)
                return null;
            foreach (var ad in adAppOpens)
                if (ad != null && ad.Name == adName)
                    return ad;
            return null;
        }
        #endregion

        #region Banner
        public int Banner_Count()
        {
            return adBanners == null ? 0 : adBanners.Length;
        }
        public AdMobBanner Banner_Get(int index)
        {
            if (adBanners == null || index < 0 || index >= adBanners.Length)
                return null;
            return adBanners[index];
        }
        public AdMobBanner Banner_Get(string adName)
        {
            if (adBanners == null)
                return null;
            foreach (var ad in adBanners)
                if (ad != null && ad.Name == adName)
                    return ad;
            return null;
        }
        #endregion

        #region Interstitial
        public int Interstitial_Count()
        {
            return adInterstitials == null ? 0 : adInterstitials.Length;
        }
        public AdMobInterstitial Interstitial_Get(int index)
        {
            if (adInterstitials == null || index < 0 || index >= adInterstitials.Length)
                return null;
            return adInterstitials[index];
        }
        public AdMobInterstitial Interstitial_Get(string adName)
        {
            if (adInterstitials == null)
                return null;
            foreach (var ad in adInterstitials)
                if (ad != null && ad.Name == adName)
                    return ad;
            return null;
        }
        #endregion

        #region Rewarded
        public int Rewarded_Count()
        {
            return adRewardeds == null ? 0 : adRewardeds.Length;
        }
        public AdMobRewarded Rewarded_Get(int index)
        {
            if (adRewardeds == null || index < 0 || index >= adRewardeds.Length)
                return null;
            return adRewardeds[index];
        }
        public AdMobRewarded Rewarded_Get(string adName)
        {
            if (adRewardeds == null)
                return null;
            foreach (var ad in adRewardeds)
                if (ad != null && ad.Name == adName)
                    return ad;
            return null;
        }
        #endregion
    }
}
