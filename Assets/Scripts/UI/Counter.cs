using UnityEngine;
using TMPro;

public class Counter : MonoBehaviour
{
    public TextMeshProUGUI counterText;   // Referencia al componente de texto de la UI de TextMeshPro
    public float startValue = 0f;  // Valor inicial del contador

    private float currentValue;
    private float elapsedTime;

    void Start()
    {
        currentValue = startValue;
        UpdateCounterText();
    }

    void FixedUpdate()
    {
        currentValue += Time.fixedDeltaTime;
        UpdateCounterText();
    }



    void UpdateCounterText()
    {
        counterText.text = currentValue.ToString("F2"); // Formato con 2 decimales
    }
}
