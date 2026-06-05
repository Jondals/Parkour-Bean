using UnityEngine;
using UnityEngine.UI;

public class SensibilityController : MonoBehaviour
{
    public Slider sensXSlider; // Slider para sensibilidad en X
    public Slider sensYSlider; // Slider para sensibilidad en Y

    void Start()
    {
        // Cargar los valores guardados o establecer valores predeterminados
        sensXSlider.value = PlayerPrefs.GetFloat("SensX", 100f); // Valor por defecto 100f
        sensYSlider.value = PlayerPrefs.GetFloat("SensY", 100f); // Valor por defecto 100f

        // Asignar el método al evento onValueChanged del Slider
        sensXSlider.onValueChanged.AddListener(SetSensX);
        sensYSlider.onValueChanged.AddListener(SetSensY);
    }

    void SetSensX(float value)
    {
        PlayerPrefs.SetFloat("SensX", value);
        PlayerPrefs.Save(); // Guardar los cambios inmediatamente
    }

    void SetSensY(float value)
    {
        PlayerPrefs.SetFloat("SensY", value);
        PlayerPrefs.Save(); // Guardar los cambios inmediatamente
    }
}
