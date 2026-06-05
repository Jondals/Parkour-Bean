using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    public Transform firstPersonPosition; // Posición para primera persona
    public Transform thirdPersonPosition; // Posición para tercera persona

    public bool isThirdPerson = false; // Determina si está en tercera persona
    private Transform targetPosition; // La posición a la que la cámara debe moverse

    private void Start()
    {
        // Inicializa la cámara en la posición adecuada
        SetCameraPosition();
    }

    private void Update()
    {
        // Cambia la vista al pulsar F5
        if (Input.GetKeyDown(KeyCode.F5))
        {
            isThirdPerson = !isThirdPerson;
            SetCameraPosition();
        }

        // Mueve la cámara a la posición objetivo
        if (targetPosition != null)
        {
            transform.position = targetPosition.position;
            transform.rotation = targetPosition.rotation;
        }
    }

    private void SetCameraPosition()
    {
        // Establece la posición de la cámara en función del modo de vista
        if (isThirdPerson)
        {
            targetPosition = thirdPersonPosition;
        }
        else
        {
            targetPosition = firstPersonPosition;
        }

        // Asegúrate de que la posición y rotación se actualicen correctamente
        if (targetPosition != null)
        {
            transform.position = targetPosition.position;
            transform.rotation = targetPosition.rotation;
        }
    }

    public void SetTargetPosition(Transform position)
    {
        targetPosition = position;
    }
}
