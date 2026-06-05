using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class MotionBlurController : MonoBehaviour
{
    public PostProcessVolume postProcessVolume;
    public Toggle motionBlurToggle;
    private MotionBlur motionBlur;

    void Start()
    {
        // Intentar obtener la configuración de Motion Blur
        if (postProcessVolume.profile.TryGetSettings(out motionBlur))
        {
            // Cargar el estado guardado del Motion Blur
            bool isActive = PlayerPrefs.GetInt("MotionBlur", 0) == 1;
            motionBlur.enabled.value = isActive;

            // Configurar el estado inicial del toggle
            if (motionBlurToggle != null)
            {
                motionBlurToggle.isOn = isActive;
                motionBlurToggle.onValueChanged.AddListener(SetMotionBlur);
            }
        }
        else
        {
            Debug.LogError("No se encontró la configuración de Motion Blur en el perfil.");
        }
    }

    public void SetMotionBlur(bool isActive)
    {
        if (motionBlur != null)
        {
            // Activar o desactivar el Motion Blur según el parámetro
            motionBlur.enabled.value = isActive;

            // Guardar el estado del Motion Blur
            PlayerPrefs.SetInt("MotionBlur", isActive ? 1 : 0);
            PlayerPrefs.Save();

            Debug.Log("Motion Blur establecido a: " + isActive);
        }
        else
        {
            Debug.LogError("Motion Blur no está inicializado.");
        }
    }
}
