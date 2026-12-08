using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MobileGameProject.Framework
{
    public class TempSceneLoader : MonoBehaviour
    {
        public void Begin(string sceneToReload, string emptyScene) => StartCoroutine(CleanReload(sceneToReload, emptyScene));

        private IEnumerator CleanReload(string sceneToReload, string emptyScene)
        {
            yield return SceneManager.LoadSceneAsync(emptyScene);
            yield return null;

            SceneManager.LoadScene(sceneToReload);
            yield return null;

            Destroy(gameObject);
        }
    }
}