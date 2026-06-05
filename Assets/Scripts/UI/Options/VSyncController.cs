using UnityEngine;
using UnityEngine.UI;

public class VSyncController : MonoBehaviour
{
    public Toggle vSyncToggle; // El Toggle que controla el V-Sync

    void Start()
    {
        // Cargar el estado de V-Sync guardado, o establecerlo a activado si no existe
        int vSyncState = PlayerPrefs.GetInt("VSyncState", 1);
        QualitySettings.vSyncCount = vSyncState;
        vSyncToggle.isOn = vSyncState > 0;

        // Asignar el método al evento onValueChanged del Toggle
        vSyncToggle.onValueChanged.AddListener(ToggleVSync);
    }

    // Método para activar o desactivar el V-Sync
    void ToggleVSync(bool isOn)
    {
        if (isOn)
        {
            QualitySettings.vSyncCount = 1; // Activar V-Sync
            PlayerPrefs.SetInt("VSyncState", 1); // Guardar la configuración
        }
        else
        {
            QualitySettings.vSyncCount = 0; // Desactivar V-Sync
            PlayerPrefs.SetInt("VSyncState", 0); // Guardar la configuración
        }

        PlayerPrefs.Save(); // Guardar los cambios en PlayerPrefs
    }
}
