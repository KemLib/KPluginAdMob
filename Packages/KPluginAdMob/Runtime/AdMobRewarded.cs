using GoogleMobileAds.Api;
using KTool.Advertisement;
using KTool.Cron;
using KTool.Init;
using System;
using UnityEngine;

namespace KPlugin.AdMob
{
    public class AdMobRewarded : AdRewarded, IIniter
    {
        #region Properties
        private const string ERROR_LOAD_FAIL = "Ad Rewarded load fail code: {0}",
            ERROR_DISPLAY_FAIL = "Ad Rewarded display fail code: {0}",
            ERROR_SHOW_FAIL_AD_NOT_READY = "Ad Rewarded show fail: ad not ready",
            ERROR_SHOW_FAIL_AD_IS_SHOWED = "Ad Rewarded show fail: ad is showing";
        private const int AD_EXPIRE_HOUR = 4;

        [SerializeField]
        private bool initIndispensable;
        [SerializeField]
        private bool setInstance;
        [SerializeField, SelectAdId(AdMobAdType.Rewarded)]
        private int indexAd = 0;

        private bool isInit,
            isLoading;
        private int attemptLoad;
        private RewardedAd adObject;
        private DateTime expireTime;
        private InitTrackingSource initTrackingSource;
        private CronObject cronLoad;

        public event Action OnAdImpressionRecorded;

        public string AdId => AdMobSetting.GetAdId(AdMobAdType.Rewarded, indexAd);
        public override bool IsAutoReload
        {
            get => base.IsAutoReload;
            protected set
            {
                base.IsAutoReload = value;
                if (base.IsAutoReload)
                    Load();
            }
        }
        public override bool IsReady => base.IsReady && adObject != null && adObject.CanShowAd();
        #endregion

        #region Unity Event
        private void Update()
        {
            Update_ExpireTime();
        }
        private void OnDestroy()
        {
            if (instance != null && instance.GetEntityId() == GetEntityId())
                instance = null;
            Destroy();
        }
        #endregion

        #region Init
        public IInitTracking InitBegin()
        {
            if (IsDestroy)
                return IInitTracking.Fail;
            if (initTrackingSource != null)
                return initTrackingSource;
            if (IsLoaded)
                return IInitTracking.Success;
            //
            initTrackingSource = new InitTrackingSource(initIndispensable);
            OnAdLoaded += Init_OnAdLoaded;
            Load();
            return initTrackingSource;
        }

        public void InitEnd()
        {

        }
        private void Init_OnAdLoaded(AdBase source, bool isSuccess)
        {
            OnAdLoaded -= Init_OnAdLoaded;
            if (initTrackingSource != null)
            {
                if (isSuccess)
                    initTrackingSource.CompleteSuccess();
                else
                    initTrackingSource.CompleteFail();
            }
            initTrackingSource = null;
        }
        #endregion

        #region Methods
        public override void Load()
        {
            if (IsDestroy)
                return;
            //
            if (!isInit)
            {
                isInit = true;
                //
                if (setInstance)
                    instance = this;
            }
            //
            Ad_Create();
        }
        public override void Destroy()
        {
            if (IsDestroy)
                return;
            //
            IsDestroy = true;
            Ad_CancelCron();
            if (isInit)
            {
                Ad_Destroy();
            }
            else
            {
                PushEvent_Destroy();
            }
        }
        protected override bool OnShow(out string error)
        {
            if (IsShow)
            {
                error = ERROR_SHOW_FAIL_AD_IS_SHOWED;
                return false;
            }
            if (!IsReady)
            {
                error = ERROR_SHOW_FAIL_AD_NOT_READY;
                return false;
            }
            //
            IsShow = true;
            adObject.Show(Ad_Rewarded);
            //
            error = string.Empty;
            return true;
        }
        private void Update_ExpireTime()
        {
            if (!IsReady || IsShow || DateTime.Now < expireTime)
                return;
            //
            IsLoaded = false;
            Load();
        }
        #endregion

        #region Ad Event
        private void Ad_EventRegister()
        {
            adObject.OnAdFullScreenContentOpened += Ad_OnFullScreenContentOpened;
            adObject.OnAdFullScreenContentFailed += Ad_OnFullScreenContentFailed;
            adObject.OnAdClicked += Ad_OnClicked;
            adObject.OnAdFullScreenContentClosed += Ad_OnFullScreenContentClosed;
            adObject.OnAdPaid += Ad_OnPaid;
            adObject.OnAdImpressionRecorded += Ad_OnImpressionRecorded;
        }
        private void Ad_EventUnRegister()
        {
            adObject.OnAdFullScreenContentOpened -= Ad_OnFullScreenContentOpened;
            adObject.OnAdFullScreenContentFailed -= Ad_OnFullScreenContentFailed;
            adObject.OnAdClicked -= Ad_OnClicked;
            adObject.OnAdFullScreenContentClosed -= Ad_OnFullScreenContentClosed;
            adObject.OnAdPaid -= Ad_OnPaid;
            adObject.OnAdImpressionRecorded -= Ad_OnImpressionRecorded;
        }
        #endregion

        #region Ad
        private void Ad_CancelCron()
        {
            if (cronLoad == null)
                return;
            cronLoad.Cancel();
            cronLoad = null;
        }
        private void Ad_ReleaseNative()
        {
            if (adObject == null)
                return;
            Ad_EventUnRegister();
            adObject.Destroy();
            adObject = null;
        }
        private void Ad_Destroy()
        {
            Ad_ReleaseNative();
            PushEvent_Destroy();
        }
        private void Ad_Create()
        {
            if (IsDestroy || IsLoaded || isLoading)
                return;
            isLoading = true;
            //
            Ad_ReleaseNative();
            //
            float delay = attemptLoad > 0 ? Mathf.Pow(2, attemptLoad) : 0;
            if (delay <= 0 && (AdMobManager.IsReady() || AdMobManager.IsInitFinished()))
            {
                Ad_LoadAd();
            }
            else
            {
                cronLoad = CronObject.Create()
                    .Add(ConditionReadTime.Create(delay))
                    .Add(ConditionDelegate.Create(Ad_CanContinueAfterInit))
                    .Add(CallbackAction.Create(Ad_LoadAd));
                cronLoad.Run();
            }
        }
        private bool Ad_CanContinueAfterInit()
        {
            return AdMobManager.IsReady() || AdMobManager.IsInitFinished();
        }
        private void Ad_LoadAd()
        {
            cronLoad = null;
            if (IsDestroy)
            {
                isLoading = false;
            }
            else if (!AdMobManager.IsReady())
            {
                isLoading = false;
                PushEvent_Loaded(false);
            }
            else
            {
                AdRequest adRequest = new AdRequest();
                RewardedAd.Load(AdId, adRequest, Ad_OnLoadComplete);
            }
        }
        private void Ad_OnLoadComplete(RewardedAd adObject, LoadAdError error)
        {
            Utility.ExecuteOnMainThread(() => Ad_OnLoadComplete_MainThread(adObject, error));
        }
        private void Ad_OnLoadComplete_MainThread(RewardedAd loadedAd, LoadAdError error)
        {
            if (this == null)
            {
                if (loadedAd != null)
                    loadedAd.Destroy();
                return;
            }
            //
            isLoading = false;
            if (error != null || loadedAd == null)
            {
                if (IsDestroy)
                    return;
                //
                attemptLoad = Mathf.Min(attemptLoad + 1, 6);
                if (error != null)
                    Debug.LogWarning(string.Format(ERROR_LOAD_FAIL, error.GetCode()));
                PushEvent_Loaded(false);
                //
                if (IsAutoReload)
                    Ad_Create();
            }
            else
            {
                if (IsDestroy)
                {
                    loadedAd.Destroy();
                    return;
                }
                //
                IsLoaded = true;
                attemptLoad = 0;
                expireTime = DateTime.Now + TimeSpan.FromHours(AD_EXPIRE_HOUR);
                this.adObject = loadedAd;
                Ad_EventRegister();
                //
                PushEvent_Loaded(true);
            }
        }
        private void Ad_OnFullScreenContentOpened()
        {
            Utility.ExecuteOnMainThread(Ad_OnFullScreenContentOpened_MainThread);
        }
        private void Ad_OnFullScreenContentOpened_MainThread()
        {
            if (this == null)
                return;
            PushEvent_Displayed(true);
        }
        private void Ad_OnFullScreenContentFailed(AdError adError)
        {
            Utility.ExecuteOnMainThread(() => Ad_OnFullScreenContentFailed_MainThread(adError));
        }
        private void Ad_OnFullScreenContentFailed_MainThread(AdError adError)
        {
            if (this == null)
                return;
            //
            IsShow = false;
            IsLoaded = false;
            if (adError != null)
                Debug.LogWarning(string.Format(ERROR_DISPLAY_FAIL, adError.GetCode()));
            PushEvent_Displayed(false);
            //
            Ad_OnClosedOrFailed();
        }
        private void Ad_OnClicked()
        {
            Utility.ExecuteOnMainThread(Ad_OnClicked_MainThread);
        }
        private void Ad_OnClicked_MainThread()
        {
            if (this == null)
                return;
            PushEvent_Clicked();
        }
        private void Ad_OnFullScreenContentClosed()
        {
            Utility.ExecuteOnMainThread(Ad_OnFullScreenContentClosed_MainThread);
        }
        private void Ad_OnFullScreenContentClosed_MainThread()
        {
            if (this == null)
                return;
            //
            IsShow = false;
            IsLoaded = false;
            PushEvent_Hidden();
            //
            Ad_OnClosedOrFailed();
        }
        private void Ad_OnClosedOrFailed()
        {
            if (IsDestroy)
            {
                Ad_Destroy();
            }
            else
            {
                Ad_ReleaseNative();
                if (IsAutoReload)
                    Ad_Create();
            }
        }
        private void Ad_OnPaid(AdValue adValue)
        {
            Utility.ExecuteOnMainThread(() => Ad_OnPaid_MainThread(adValue));
        }
        private void Ad_OnPaid_MainThread(AdValue adValue)
        {
            if (this == null || adValue == null)
                return;
            //
            AdRevenuePaid revenuePaid = new AdRevenuePaid(
                source: AdMobManager.ADMOB_SCOURCE,
                network_name: AdMobManager.ADMOB_SCOURCE,
                idAd: AdId,
                adType: AdType,
                countryCode: AdMobManager.ADMOB_COUNTRY_CODE,
                placement: Placement,
                value: adValue.Value / AdMobManager.VALUE_SCALE,
                currency: adValue.CurrencyCode);
            //
            PushEvent_RevenuePaid(revenuePaid);
        }
        private void Ad_OnImpressionRecorded()
        {
            Utility.ExecuteOnMainThread(Ad_OnImpressionRecorded_MainThread);
        }
        private void Ad_OnImpressionRecorded_MainThread()
        {
            if (this == null)
                return;
            OnAdImpressionRecorded?.Invoke();
        }
        private void Ad_Rewarded(Reward reward)
        {
            Utility.ExecuteOnMainThread(() => Ad_Rewarded_MainThread(reward));
        }
        private void Ad_Rewarded_MainThread(Reward reward)
        {
            if (this == null || reward == null)
                return;
            AdRewardReceived rewardReceived = new AdRewardReceived(string.Empty, true, reward.Amount);
            PushEvent_ReceivedReward(rewardReceived);
        }
        #endregion
    }
}
