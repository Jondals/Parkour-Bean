using UnityEngine;

public class CameraCollision : MonoBehaviour
{
    public float minDistance = 1f; // Distancia mínima de la cámara al objetivo
    public float maxDistance = 5f; // Distancia máxima de la cámara al objetivo
    public float smooth = 10f; // Suavizado para la interpolación de la posición de la cámara
    public LayerMask collisionLayers; // Capas con las que la cámara puede colisionar

    private Vector3 initialLocalPosition; // Posición inicial local de la cámara
    private float distance;

    void Start()
    {
        // Configura la dirección y la distancia inicial
        initialLocalPosition = transform.localPosition;
        distance = initialLocalPosition.magnitude;
        Debug.Log($"Initial Local Position: {initialLocalPosition}, Initial Distance: {distance}");
    }

    void Update()
    {
        // Calcula la posición deseada en función de la dirección inicial
        Vector3 direction = initialLocalPosition.normalized;
        Vector3 origin = transform.parent.position; // Origen del Raycast basado en el padre
        Vector3 desiredPosition = origin + direction * maxDistance; // Posición deseada

        RaycastHit hit;

        // Realizar un Raycast para detectar colisiones
        if (Physics.Raycast(origin, direction, out hit, maxDistance, collisionLayers))
        {
            distance = Mathf.Clamp(hit.distance * 0.85f, minDistance, maxDistance);
            Debug.Log($"Raycast Hit: Distance = {hit.distance}, Position = {hit.point}");
        }
        else
        {
            distance = maxDistance;
            Debug.Log("No Hit detected, setting distance to maxDistance");
        }

        // Ajustar la posición de la cámara basándose en la distancia calculada
        Vector3 newCameraPosition = direction * distance;
        transform.localPosition = Vector3.Lerp(transform.localPosition, newCameraPosition, smooth * Time.deltaTime);

        // Depuración de la posición actual y deseada
        Debug.Log($"Camera Position: {transform.localPosition}, Desired Position: {newCameraPosition}");
    }
}
