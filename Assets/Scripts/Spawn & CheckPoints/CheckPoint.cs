using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Algo ha entrado en el checkpoint: " + other.name);

        // Verificar si el objeto que entra tiene el tag 'playerObj'
        if (other.CompareTag("PlayerObj"))
        {
            Debug.Log("El jugador ha entrado en el checkpoint.");
            CheckpointManager.instance.SetCheckpoint(transform.position);

            // Desactivar el objeto checkpoint
            gameObject.SetActive(false);
        }
    }
}
