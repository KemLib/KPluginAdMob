using KTool.Advertisement;
using TMPro;
using UnityEngine;

namespace KPlugin.AdMob.Example
{
    public class PanelAdInterstitial : MonoBehaviour
    {
        #region Properties
        private const string AD_EVENT_LOADED = "Ad Interstitial: even Loaded {0}",
            AD_EVENT_DISPLAYED = "Ad Interstitial: even Displayed {0}",
            AD_EVENT_CLICKED = "Ad Interstitial: even Clicked",
            AD_EVENT_HIDDEN = "Ad Interstitial: even Hidden",
            AD_EVENT_REVENUE_PAID = "Ad Interstitial: even RevenuePaid {0}-{1}",
            AD_EVENT_DESTROY = "Ad Interstitial: even Destroy";
        private const string ERROR_ADD_EMPTY = "Ad Interstitial: No objects to select",
            ERROR_AD_IS_LOADED = "Ad Interstitial: ad is loaded",
            AD_SHOW_SUCCESS = "Ad Interstitial show success",
            ERROR_AD_SHOW_FAIL = "Ad Interstitial show fail: {0}";

        [SerializeField]
        private TMP_Dropdown dropdownAd;

        private PanelLog panelLog;
        private AdMobInterstitial selectAd;

        private AdMobManager manager => AdMobManager.Instance;
        public bool IsShow => gameObject.activeSelf;
        public int Count => dropdownAd == null ? 0 : dropdownAd.options.Count;
        public AdMobInterstitial SelectAd => selectAd;
        #endregion

        #region Unity Events

        #endregion

        #region Methods
        public void Init(PanelLog panelLog)
        {
            this.panelLog = panelLog;
            //
            if (dropdownAd == null)
                return;
            if (manager == null || manager.Interstitial_Count() == 0)
            {
                dropdownAd.options.Clear();
                return;
            }
            //
            dropdownAd.options.Clear();
            int count = manager.Interstitial_Count();
            for (int i = 0; i < count; i++)
            {
                AdMobInterstitial ad = manager.Interstitial_Get(i);
                if (ad == null)
                    continue;
                dropdownAd.options.Add(new TMP_Dropdown.OptionData(ad.Name));
            }
            dropdownAd.value = 0;
        }
        public void Show()
        {
            if (IsShow)
                return;
            //
            if (Count == 0)
            {
                if (panelLog != null)
                    panelLog.AddLog(ERROR_ADD_EMPTY);
                return;
            }
            gameObject.SetActive(true);
            if (dropdownAd != null)
                OnSelectAd(dropdownAd.value);
        }
        public void Hide()
        {
            if (!IsShow)
                return;
            //
            gameObject.SetActive(false);
            SelectAd_EventUnRegister();
            selectAd = null;
        }
        #endregion

        #region Unity Events
        public void OnSelectAd(int value)
        {
            SelectAd_EventUnRegister();
            selectAd = manager == null ? null : manager.Interstitial_Get(value);
            SelectAd_EventRegister();
        }
        public void OnClick_Load()
        {
            if (!IsShow || SelectAd == null)
                return;
            //
            if (SelectAd.IsLoaded)
            {
                if (panelLog != null)
                    panelLog.AddLog(ERROR_AD_IS_LOADED);
            }
            else
                SelectAd.Load();
        }
        public void OnClick_Show()
        {
            if (!IsShow || SelectAd == null)
                return;
            //
            IAdTracking adTracking = SelectAd.Show();
            if (panelLog == null || adTracking == null)
                return;
            if (adTracking.IsComplete)
                panelLog.AddLog(AD_SHOW_SUCCESS);
            else
                panelLog.AddLog(string.Format(ERROR_AD_SHOW_FAIL, adTracking.ErrorMessage));
        }
        #endregion

        #region Ad Event
        private void SelectAd_EventRegister()
        {
            if (selectAd == null)
                return;
            //
            selectAd.OnAdLoaded += SelectAd_OnAdLoaded;
            selectAd.OnAdDisplayed += SelectAd_OnAdDisplayed;
            selectAd.OnAdClicked += SelectAd_OnAdClicked;
            selectAd.OnAdHidden += SelectAd_OnAdHidden;
            selectAd.OnAdRevenuePaid += SelectAd_OnAdRevenuePaid;
            selectAd.OnAdDestroy += SelectAd_OnAdDestroy;
        }
        private void SelectAd_EventUnRegister()
        {
            if (selectAd == null)
                return;
            //
            selectAd.OnAdLoaded -= SelectAd_OnAdLoaded;
            selectAd.OnAdDisplayed -= SelectAd_OnAdDisplayed;
            selectAd.OnAdClicked -= SelectAd_OnAdClicked;
            selectAd.OnAdHidden -= SelectAd_OnAdHidden;
            selectAd.OnAdRevenuePaid -= SelectAd_OnAdRevenuePaid;
            selectAd.OnAdDestroy -= SelectAd_OnAdDestroy;
        }
        private void SelectAd_OnAdLoaded(AdBase adSource, bool isSuccess)
        {
            panelLog?.AddLog(string.Format(AD_EVENT_LOADED, isSuccess));
        }
        private void SelectAd_OnAdDisplayed(AdBase adSource, bool isSuccess, string placement)
        {
            panelLog?.AddLog(string.Format(AD_EVENT_DISPLAYED, isSuccess));
        }
        private void SelectAd_OnAdClicked(AdBase adSource, string placement)
        {
            panelLog?.AddLog(AD_EVENT_CLICKED);
        }
        private void SelectAd_OnAdHidden(AdBase adSource, string placement)
        {
            panelLog?.AddLog(AD_EVENT_HIDDEN);
        }
        private void SelectAd_OnAdRevenuePaid(AdBase adSource, AdRevenuePaid revenuePaid, string placement)
        {
            panelLog?.AddLog(string.Format(AD_EVENT_REVENUE_PAID, revenuePaid.Value, revenuePaid.Currency));
        }
        private void SelectAd_OnAdDestroy(AdBase adSource)
        {
            panelLog?.AddLog(AD_EVENT_DESTROY);
        }
        #endregion
    }
}
