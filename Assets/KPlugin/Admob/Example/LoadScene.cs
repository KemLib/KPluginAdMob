using KTool.Attribute;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KPlugin.AdMob.Example
{
    public class LoadScene : MonoBehaviour
    {
        #region Properties
        [SerializeField, SelectScene]
        private string sceneName;
        #endregion

        #region Methods Unity

        #endregion

        #region Methods
        public void NextScene()
        {
            SceneManager.LoadScene(sceneName);
        }
        #endregion
    }
}
