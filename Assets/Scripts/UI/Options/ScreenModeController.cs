using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScreenModeController : MonoBehaviour
{
    public TextMeshProUGUI screenModeText; // El texto de TMP que muestra el modo de pantalla
    public Button arrowLeft;  // Botón para cambiar a la opción de la izquierda
    public Button arrowRight; // Botón para cambiar a la opción de la derecha

    private string[] screenModes = {"FullScreen", "Borderless", "Windowed"}; // Opciones de modos de pantalla
    private int currentIndex = 0; // Índice de la opción actual

    void Start()
    {
        // Cargar el índice guardado o usar el valor por defecto (0)
        currentIndex = PlayerPrefs.GetInt("ScreenModeIndex", 0);

        // Inicializar el texto con el modo de pantalla actual
        UpdateScreenModeText();

        // Asignar los métodos a los botones
        arrowLeft.onClick.AddListener(SelectPreviousOption);
        arrowRight.onClick.AddListener(SelectNextOption);

        // Establecer el modo de pantalla inicial
        ApplyScreenMode(currentIndex);
    }

    // Método para seleccionar la opción anterior
    void SelectPreviousOption()
    {
        // Cambiar a la opción de pantalla anterior
        currentIndex = (currentIndex - 1 + screenModes.Length) % screenModes.Length;
        ApplyScreenMode(currentIndex);
        UpdateScreenModeText();
    }

    // Método para seleccionar la opción siguiente
    void SelectNextOption()
    {
        // Cambiar a la opción de pantalla siguiente
        currentIndex = (currentIndex + 1) % screenModes.Length;
        ApplyScreenMode(currentIndex);
        UpdateScreenModeText();
    }

    // Método para aplicar el modo de pantalla basado en el índice
    void ApplyScreenMode(int index)
    {
        switch (index)
        {
            case 0:
                // Pantalla Completa
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
            case 1:
                // Borderless
                Screen.fullScreenMode = FullScreenMode.MaximizedWindow;
                break;
            case 2:
                // Modo Ventana
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }

        // Guardar el índice del modo de pantalla actual
        PlayerPrefs.SetInt("ScreenModeIndex", index);
        PlayerPrefs.Save();
    }

    // Método para actualizar el texto que muestra el modo de pantalla actual
    void UpdateScreenModeText()
    {
        screenModeText.text = screenModes[currentIndex];
    }
}
