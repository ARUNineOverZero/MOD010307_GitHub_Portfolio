using UnityEngine;
using UnityEngine.SceneManagement;

namespace MobileGameProject.Framework
{
    public class SceneNavigator : MonoBehaviour
    {
        [SerializeField] private string _emptySceneName = "Empty";

        public void OpenMainMenu() => LoadScene("MainMenu");

        public void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);

        public void Replay()
        {
            var loader = new GameObject("TempSceneLoader");
            Object.DontDestroyOnLoad(loader);
            loader.AddComponent<TempSceneLoader>()
                  .Begin(SceneManager.GetActiveScene().name, _emptySceneName);
        }
    }
}