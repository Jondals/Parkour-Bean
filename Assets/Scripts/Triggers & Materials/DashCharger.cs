using System.Collections;
using UnityEngine;

public class DashRechargeTrigger : MonoBehaviour
{
    public float rotationSpeed = 100f; // Velocidad de rotación configurable
    public float rechargeDelay = 0.5f; // Tiempo de retraso antes de recargar el dash
    public Transform canvasTransform; // Transform del Canvas para mantenerlo estático
    public AudioClip rechargeSound; // Clip de sonido para reproducir
    private AudioManager audioManager; // Referencia al AudioManager
    private bool isRecharging = false; // Controlar si la recarga está en proceso

    private Quaternion initialCanvasRotation; // Rotación inicial del Canvas

    private void Start()
    {
        if (canvasTransform == null)
        {
            Debug.LogWarning("CanvasTransform is not assigned.");
        }
        else
        {
            initialCanvasRotation = canvasTransform.rotation;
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
        // Verifica si el objeto que colisiona tiene el tag "PlayerObj" y si no está en proceso de recarga
        if (other.CompareTag("PlayerObj") && !isRecharging)
        {
            // Busca el objeto Player con el tag "Player"
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                StartCoroutine(RechargeAllDashes(player));
            }
            else
            {
                Debug.LogWarning("No object with tag 'Player' found in the scene.");
            }
        }
    }

    private IEnumerator RechargeAllDashes(GameObject player)
    {
        isRecharging = true;

        // Espera el tiempo de retraso antes de comenzar la recarga
        yield return new WaitForSeconds(rechargeDelay);

        // Obtener el script 'Dashing' del jugador
        Dashing dashingScript = player.GetComponent<Dashing>();
        if (dashingScript != null)
        {
            // Recargar todos los dashes del jugador
            dashingScript.currentDashCharges = dashingScript.maxDashCharges;
            dashingScript.UpdateDashUI(); // Actualiza la UI del dash

            // Reproduce el sonido si se ha asignado un clip
            if (audioManager != null && rechargeSound != null)
            {
                audioManager.PlaySFX(rechargeSound);
                Debug.Log("Playing sound: " + rechargeSound.name);
            }
            else
            {
                Debug.LogWarning("AudioManager or rechargeSound is not assigned.");
            }

            Debug.Log("All dashes recharged!");
        }
        else
        {
            Debug.LogWarning("No Dashing script found on Player");
        }

        // Desactivar el objeto inmediatamente después de recargar
        gameObject.SetActive(false);

        isRecharging = false;
    }
}
