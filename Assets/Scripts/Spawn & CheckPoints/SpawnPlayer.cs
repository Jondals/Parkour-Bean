using UnityEngine;
using System.Collections;
using TMPro; // Si usas TextMeshPro, si usas UI.Text, cambia esto

public class SpawnPlayer : MonoBehaviour
{
    public Transform spawnPoint; // Asigna la posición inicial (spawn) en el Inspector
    public TextMeshProUGUI countdownText; // Referencia al texto UI dentro del CountDownPanel
    public GameObject countDownPanel; // Referencia al objeto CountDownPanel
    private AudioManager audioManager; // Referencia al AudioManager
    private PlayerMovement playerMovement; // Referencia al script de movimiento del jugador
    private Rigidbody playerRigidbody; // Referencia al Rigidbody del jugador

    void Start()
    {
        // Encuentra el AudioManager en la escena
        audioManager = FindObjectOfType<AudioManager>();
        if (audioManager == null)
        {
            //Debug.LogWarning("AudioManager not found in the scene.");
        }

        // Encuentra el script de movimiento del jugador en la escena
        playerMovement = FindObjectOfType<PlayerMovement>();
        if (playerMovement == null)
        {
            Debug.LogWarning("PlayerMovement script not found in the scene.");
        }

        // Encuentra el Rigidbody del jugador
        if (playerMovement != null)
        {
            playerRigidbody = playerMovement.GetComponent<Rigidbody>();
            if (playerRigidbody == null)
            {
                Debug.LogWarning("Rigidbody not found on PlayerMovement object.");
            }
        }

        // Asegúrate de que el panel de cuenta regresiva esté desactivado al inicio
        if (countDownPanel != null)
        {
            countDownPanel.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerObj"))
        {
            StartCoroutine(TeleportWithDelay(other));
        }
    }

    private IEnumerator TeleportWithDelay(Collider player)
    {
        // Reproduce el sonido de muerte
        if (audioManager != null)
        {
            audioManager.PlayDeathSound();
        }

        // Espera 0.1 segundos antes de teletransportar
        yield return new WaitForSeconds(0.1f);

        // Desactiva el movimiento del jugador
        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        // Desactiva el Rigidbody y el Collider para congelar el movimiento
        if (playerRigidbody != null)
        {
            playerRigidbody.isKinematic = true; // Congelar el Rigidbody
        }

        // Desactiva el Collider si existe
        Collider playerCollider = player.GetComponent<Collider>();
        if (playerCollider != null)
        {
            playerCollider.enabled = false;
        }

        // Teletransporta al jugador
        Vector3 targetPosition = CheckpointManager.instance.GetCurrentCheckpoint(spawnPoint.position);
        player.transform.parent.position = targetPosition; // Teletransportar el objeto padre (Player)
        Debug.Log("Jugador teletransportado a: " + targetPosition);

        // Activar el panel de cuenta regresiva
        if (countDownPanel != null)
        {
            countDownPanel.SetActive(true);
        }

        // Mostrar cuenta regresiva
        if (countdownText != null)
        {
            for (int i = 3; i > 0; i--)
            {
                countdownText.text = i.ToString();
                yield return new WaitForSeconds(1f);
            }
        }

        // Desactivar el panel de cuenta regresiva
        if (countDownPanel != null)
        {
            countDownPanel.SetActive(false);
        }

        // Reactivar el movimiento del jugador
        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        // Reactiva el Rigidbody y el Collider
        if (playerRigidbody != null)
        {
            playerRigidbody.isKinematic = false;
        }

        if (playerCollider != null)
        {
            playerCollider.enabled = true;
        }
    }
}
