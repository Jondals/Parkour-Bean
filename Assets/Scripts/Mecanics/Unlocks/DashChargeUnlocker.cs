using System.Collections;
using UnityEngine;

public class DashChargeUnlocker : MonoBehaviour
{
    public float rotationSpeed = 100f; // Velocidad de rotación configurable
    public int additionalCharges = 1; // Cantidad de cargas adicionales a desbloquear
    public Transform canvasTransform; // Transform del Canvas para mantenerlo estático
    public AudioClip unlockSound; // Clip de sonido para reproducir
    private AudioManager audioManager; // Referencia al AudioManager
    private bool isUnlocking = false; // Controlar si el desbloqueo está en proceso

    private Quaternion initialCanvasRotation; // Rotación inicial del Canvas

    private void Start()
    {
        if (canvasTransform != null)
        {
            initialCanvasRotation = canvasTransform.rotation;
        }
        else
        {
            Debug.LogWarning("CanvasTransform is not assigned.");
        }

        // Encuentra el AudioManager en la escena
        audioManager = FindObjectOfType<AudioManager>();
        if (audioManager == null)
        {
            Debug.LogWarning("AudioManager not found in the scene.");
        }
    }

    private void Update()
    {
        // Rotar el objeto sobre su propio eje Y
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);

        // Mantener el Canvas en su orientación global original
        if (canvasTransform != null)
        {
            canvasTransform.rotation = initialCanvasRotation;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log($"OnTriggerEnter called. Collider: {other.gameObject.name}");

        if (other.CompareTag("PlayerObj") && !isUnlocking)
        {
            //Debug.Log("Collider has tag PlayerObj.");

            // Busca el objeto Player con el tag "Player"
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                //Debug.Log("Player object found.");
                StartCoroutine(UnlockDashCharges(player));
            }
            else
            {
                Debug.LogWarning("No object with tag 'Player' found in the scene.");
            }
        }
        else
        {
            //Debug.LogWarning("Collider does not have the tag 'PlayerObj' or isUnlocking is true.");
        }
    }

    private IEnumerator UnlockDashCharges(GameObject player)
    {
        isUnlocking = true;

        // Espera un tiempo antes de desbloquear las cargas
        yield return new WaitForSeconds(0.5f);

        // Obtener el script 'Dashing' del jugador
        Dashing dashingScript = player.GetComponent<Dashing>();
        if (dashingScript != null)
        {
            // Aumentar el número máximo de cargas
            dashingScript.maxDashCharges += additionalCharges;

            // Recargar las cargas del dash al máximo
            dashingScript.currentDashCharges = dashingScript.maxDashCharges;
            dashingScript.UpdateDashUI(); // Actualiza la UI del dash

            // Reproduce el sonido si se ha asignado un clip
            if (audioManager != null && unlockSound != null)
            {
                audioManager.PlaySFX(unlockSound);
                Debug.Log("Playing sound: " + unlockSound.name);
            }
            else
            {
                //Debug.LogWarning("AudioManager or unlockSound is not assigned.");
            }

            Debug.Log("Dash charges unlocked and recharged!");
        }
        else
        {
            Debug.LogWarning("No Dashing script found on Player");
        }

        // Desactivar el objeto inmediatamente después de desbloquear
        gameObject.SetActive(false);

        isUnlocking = false;
    }
}
