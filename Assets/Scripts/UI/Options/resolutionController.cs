using UnityEngine;
using TMPro;
using System.Linq;
using System.Collections.Generic;

public class ResolutionController : MonoBehaviour
{
    public TMP_Dropdown resolutionDropdown; // El Dropdown de resoluciones

    private List<Resolution> uniqueResolutions; // Lista de resoluciones únicas

    void Start()
    {
        // Crear un HashSet para garantizar la unicidad de resoluciones (ancho, alto y tasa de refresco)
        var resolutionSet = new HashSet<string>();

        // Filtrar resoluciones únicas y ordenarlas
        uniqueResolutions = Screen.resolutions
            .Where(res => resolutionSet.Add($"{res.width}x{res.height}@{res.refreshRateRatio.numerator}/{res.refreshRateRatio.denominator}"))
            .OrderByDescending(r => r.width * r.height) // Ordenar por tamaño
            .ThenByDescending(r => r.refreshRateRatio.numerator / r.refreshRateRatio.denominator) // Ordenar por tasa de refresco
            .ToList();

        // Limpiar las opciones del Dropdown
        resolutionDropdown.ClearOptions();

        // Crear una lista de opciones de Dropdown
        var options = new List<string>();

        // Obtener la resolución guardada o la más cercana
        int savedResolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", GetClosestResolutionIndex());

        // Agregar cada resolución a la lista de opciones
        foreach (var res in uniqueResolutions)
        {
            float refreshRateHz = (float)res.refreshRateRatio.numerator / res.refreshRateRatio.denominator;
            string option = $"{res.width} x {res.height}  {refreshRateHz}Hz";
            options.Add(option);
        }

        // Añadir las opciones al Dropdown
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = savedResolutionIndex;
        resolutionDropdown.RefreshShownValue();

        // Asignar el método al evento onValueChanged del Dropdown
        resolutionDropdown.onValueChanged.AddListener(SetResolution);

        // Aplicar la resolución guardada
        SetResolution(savedResolutionIndex);
    }

    // Método para establecer la resolución basada en la selección del Dropdown
    void SetResolution(int resolutionIndex)
    {
        Resolution selectedResolution = uniqueResolutions[resolutionIndex];
        Screen.SetResolution(selectedResolution.width, selectedResolution.height, Screen.fullScreenMode);

        // Guardar la resolución seleccionada
        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
        PlayerPrefs.Save();

        //Debug.Log("Resolución cambiada a: " + selectedResolution.width + " x " + selectedResolution.height);
    }

    // Método para encontrar la resolución más cercana a la actual
    int GetClosestResolutionIndex()
    {
        Resolution currentResolution = Screen.currentResolution;
        for (int i = 0; i < uniqueResolutions.Count; i++)
        {
            if (uniqueResolutions[i].width == currentResolution.width &&
                uniqueResolutions[i].height == currentResolution.height &&
                uniqueResolutions[i].refreshRateRatio.Equals(currentResolution.refreshRateRatio))
            {
                return i;
            }
        }
        // Si no encuentra una coincidencia, retornar el primer índice
        return 0;
    }
}
