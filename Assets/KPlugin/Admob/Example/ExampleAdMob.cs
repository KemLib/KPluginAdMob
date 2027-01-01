using UnityEngine;

namespace KPlugin.AdMob.Example
{
    public class ExampleAdMob : MonoBehaviour
    {
        #region Properties
        [SerializeField]
        private PanelLog panelLog;
        [SerializeField]
        private PanelAdAppOpen panelAdAppOpen;
        [SerializeField]
        private PanelAdBanner panelAdBanner;
        [SerializeField]
        private PanelAdInterstitial panelAdInterstitial;
        [SerializeField]
        private PanelAdRewarded panelAdRewarded;
        #endregion

        #region Unity Events
        public void Start()
        {
            Init();
        }
        #endregion

        #region Methods
        private void Init()
        {
            if (panelLog == null || panelAdAppOpen == null || panelAdBanner == null || panelAdInterstitial == null || panelAdRewarded == null)
                return;
            //
            panelLog.Init();
            panelAdAppOpen.Init(panelLog);
            panelAdBanner.Init(panelLog);
            panelAdInterstitial.Init(panelLog);
            panelAdRewarded.Init(panelLog);
            //
            panelAdAppOpen.Show();
        }
        #endregion

        #region Ui Event
        public void OnClick_AppOpen()
        {
            if (panelAdAppOpen == null)
                return;
            panelAdAppOpen.Show();
            panelAdBanner?.Hide();
            panelAdInterstitial?.Hide();
            panelAdRewarded?.Hide();
        }
        public void OnClick_Banner()
        {
            if (panelAdBanner == null)
                return;
            panelAdAppOpen?.Hide();
            panelAdBanner.Show();
            panelAdInterstitial?.Hide();
            panelAdRewarded?.Hide();
        }
        public void OnClick_Interstitial()
        {
            if (panelAdInterstitial == null)
                return;
            panelAdAppOpen?.Hide();
            panelAdBanner?.Hide();
            panelAdInterstitial.Show();
            panelAdRewarded?.Hide();
        }
        public void OnClick_Rewarded()
        {
            if (panelAdRewarded == null)
                return;
            panelAdAppOpen?.Hide();
            panelAdBanner?.Hide();
            panelAdInterstitial?.Hide();
            panelAdRewarded.Show();
        }
        public void OnClick_RewardedInterstitial()
        {
            panelAdAppOpen?.Hide();
            panelAdBanner?.Hide();
            panelAdInterstitial?.Hide();
            panelAdRewarded?.Hide();
        }
        #endregion
    }
}
