using UnityEngine;

public class RotateObject : MonoBehaviour
{
    // Velocidad de rotación en grados por segundo.
    public float rotationSpeed = 90.0f;

    void Update()
    {
        // Calcular la cantidad de rotación en el eje Y.
        float xRotation = rotationSpeed * Time.deltaTime;

        // Aplicar la rotación al objeto.
        transform.Rotate(xRotation, 0, 0);
    }
}
