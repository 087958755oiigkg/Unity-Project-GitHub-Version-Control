using UnityEngine;
using UnityEngine.SceneManagement;

namespace RollABall
{
    /// <summary>
    /// 場景切換：掛在各場景的 UIManager 上，由 Button 的 On Click() 呼叫 GoToScene，
    /// 參數填場景名稱（MainMenu 或 Main）。場景必須已加入 Build Profiles 的 Scene List。
    /// </summary>
    public class SceneNavigation : MonoBehaviour
    {
        public void GoToScene(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogWarning("[SceneNavigation] 未指定場景名稱。", this);
                return;
            }

            SceneManager.LoadScene(sceneName);
        }
    }
}
