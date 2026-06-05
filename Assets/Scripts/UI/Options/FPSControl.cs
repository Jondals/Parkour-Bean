using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FPSControl : MonoBehaviour
{
    public TextMeshProUGUI fpsText; // El texto de TMP que muestra la tasa de FPS
    public Button buttonLeft; // Botón para disminuir FPS
    public Button buttonRight; // Botón para aumentar FPS

    private int[] fpsOptions = { 30, 60, 144, 180, -1 }; // Opciones de FPS: -1 para ilimitado
    private int currentIndex;

    void Start()
    {
        // Cargar el índice guardado o usar el valor por defecto (2 que corresponde a 60 FPS)
        currentIndex = PlayerPrefs.GetInt("FPSIndex", 2);

        // Aplicar el límite de FPS cargado
        ApplyFPSLimit(fpsOptions[currentIndex]);

        // Inicializar el texto de FPS
        UpdateFPSText();

        // Asignar los métodos a los botones
        buttonLeft.onClick.AddListener(DecreaseFPS);
        buttonRight.onClick.AddListener(IncreaseFPS);
    }

    void DecreaseFPS()
    {
        // Cambiar a la opción de FPS anterior
        currentIndex = (currentIndex - 1 + fpsOptions.Length) % fpsOptions.Length;
        ApplyFPSLimit(fpsOptions[currentIndex]);
        UpdateFPSText();
    }

    void IncreaseFPS()
    {
        // Cambiar a la opción de FPS siguiente
        currentIndex = (currentIndex + 1) % fpsOptions.Length;
        ApplyFPSLimit(fpsOptions[currentIndex]);
        UpdateFPSText();
    }

    void ApplyFPSLimit(int fps)
    {
        Application.targetFrameRate = fps;

        // Guardar el índice de FPS seleccionado
        PlayerPrefs.SetInt("FPSIndex", currentIndex);
        PlayerPrefs.Save();
    }

    void UpdateFPSText()
    {
        string fpsTextValue = fpsOptions[currentIndex] == -1 ? "FPS: Unlimited" : $"FPS: {fpsOptions[currentIndex]}";
        fpsText.text = fpsTextValue;
    }
}
