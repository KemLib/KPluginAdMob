using KTool.Init;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KPlugin.AdMob.Example
{
    public class LoadUi : MonoBehaviour
    {
        #region Properties
        private const string TEXT_PROGRESS_FORMAT = "{0} %";
        public static LoadUi Instance
        {
            get;
            private set;
        }

        [SerializeField]
        private Image panelMenu;
        [SerializeField]
        private TextMeshProUGUI txtTaskName;
        [SerializeField]
        private Image imtProgress;
        [SerializeField]
        private TextMeshProUGUI txtProgress;

        public float Progress
        {
            get => imtProgress.fillAmount;
            set
            {
                imtProgress.fillAmount = value;
                txtProgress.text = string.Format(TEXT_PROGRESS_FORMAT, Mathf.FloorToInt(imtProgress.fillAmount * 100));
            }
        }
        public string TaskName
        {
            get => txtTaskName.text;
            set => txtTaskName.text = value;
        }
        public bool IsShow => panelMenu.gameObject.activeSelf;
        public bool IsStateChanging => false;
        #endregion

        #region Unity Event	
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                EnsureProgressImage();
                return;
            }
            //
            Destroy(gameObject);
        }
        private void OnDestroy()
        {
            if (Instance != null && Instance.GetEntityId() == GetEntityId())
                Instance = null;
        }
        private void LateUpdate()
        {
            Init_Update();
        }
        #endregion

        #region Method
        private void EnsureProgressImage()
        {
            if (imtProgress == null)
                return;
            //
            if (imtProgress.sprite == null)
            {
                Texture2D texture = Texture2D.whiteTexture;
                imtProgress.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
            }
            imtProgress.type = Image.Type.Filled;
            imtProgress.fillMethod = Image.FillMethod.Horizontal;
            imtProgress.fillOrigin = (int)Image.OriginHorizontal.Left;
        }
        private void Init_Update()
        {
            InitManager initManager = InitManager.Instance;
            if (initManager == null)
                return;
            //
            if (initManager.IsInitializing)
            {
                if (!IsShow)
                    Show();
                Progress = initManager.Progress;
                TaskName = "Init";
                return;
            }
            //
            if (!IsShow)
                return;
            Progress = initManager.Progress;
            Hide();
        }
        #endregion

        #region Init
        public void Init_OnShow()
        {
            Show();
        }
        public void Init_OnHide()
        {
            Hide();
        }
        public void Init_OnProgress(float progress)
        {
            Progress = progress;
        }
        public void Init_OnTitle(string title)
        {
            TaskName = title;
        }
        #endregion

        #region Menu Anim
        public void Show()
        {
            if (IsShow)
                return;
            Progress = 0;
            TaskName = string.Empty;
            panelMenu.gameObject.SetActive(true);
        }
        public void Hide()
        {
            if (!IsShow)
                return;
            panelMenu.gameObject.SetActive(false);
        }
        #endregion
    }
}
