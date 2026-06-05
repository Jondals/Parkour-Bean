using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{

    public void ActivateObject(GameObject obj)
    {
        if (obj != null)
        {
            obj.SetActive(true);
        }
        else
        {
            Debug.LogWarning("El objeto a activar es nulo.");
        }
    }

    public void DeactivateObject(GameObject obj)
    {
        if (obj != null)
        {
            obj.SetActive(false);
        }
        else
        {
            Debug.LogWarning("El objeto a desactivar es nulo.");
        }
    }

    public void ToggleObject(GameObject obj)
    {
        if (obj != null)
        {
            obj.SetActive(!obj.activeSelf);
        }
        else
        {
            Debug.LogWarning("El objeto a alternar es nulo.");
        }
    }

    public void QuitApplication()
    {
        Application.Quit();
    }
}