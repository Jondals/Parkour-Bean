using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AsyncLoad : MonoBehaviour
{
    [SerializeField] private Slider loadBar;
    [SerializeField] private GameObject loadPanel;

    public void SceneLoad(int sceneIndex)
    {
        loadPanel.SetActive(true);
        Time.timeScale = 1f; // Asegúrate de que el tiempo esté en escala normal antes de cargar
        StartCoroutine(LoadAsync(sceneIndex));  
    }

    IEnumerator LoadAsync(int sceneIndex)
    {
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneIndex);

        while (!asyncOperation.isDone)
        {
            //Debug.Log(asyncOperation.progress);
            loadBar.value = asyncOperation.progress / 0.9f;
            yield return null;
        }

        // Asegúrate de que el juego se reanude completamente después de la carga
        Time.timeScale = 1f;
    }
}
