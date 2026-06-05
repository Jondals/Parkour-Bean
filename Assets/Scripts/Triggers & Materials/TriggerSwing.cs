using UnityEngine;

public class TriggerSwinging : MonoBehaviour
{
    public float rotationSpeed = 100f; // Velocidad de rotación configurable
    public Transform canvasTransform; // Transform del Canvas para mantenerlo estático
    public SwingingDone scriptToActivate; // Referencia pública al script que se desea activar
    public AudioClip activationSound; // Clip de sonido para reproducir

    private Quaternion initialCanvasRotation;
    private AudioManager audioManager; // Referencia al AudioManager
    private GameObject grappleGun; // Referencia al objeto Grapple Gun

    void Start()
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
            //Debug.LogWarning("AudioManager not found in the scene.");
        }

        GameObject player = GameObject.FindWithTag("Player"); // Asegúrate de que tu Player tenga asignado el tag "Player"
        if (player != null)
        {
            //Debug.Log("Player found.");
            grappleGun = player.transform.Find("Grapple Gun")?.gameObject; // Busca directamente dentro del Player
            if (grappleGun != null)
            {
                //Debug.Log("Grapple Gun found inside Player.");
            }
            else
            {
                Debug.LogWarning("Grapple Gun not found inside Player.");
            }
        }
        else
        {
            Debug.LogWarning("Player not found in the scene.");
        }
    }

    void Update()
    {
        // Rotar solo el objeto padre sobre su propio eje Y
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);

        // Mantener el Canvas en su orientación global original
        if (canvasTransform != null)
        {
            canvasTransform.rotation = initialCanvasRotation;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerObj"))
        {
            SwingingDone swingingScript = other.GetComponentInParent<SwingingDone>();

            if (swingingScript != null)
            {
                swingingScript.enabled = true;
                Debug.Log("SwingingDone script activated!");

                // Reproduce el sonido si se ha asignado un clip
                if (audioManager != null && activationSound != null)
                {
                    audioManager.PlaySFX(activationSound);
                    Debug.Log("Playing sound: " + activationSound.name);
                }
                else
                {
                    //Debug.LogWarning("AudioManager or activationSound is not assigned.");
                }

                // Activar el Grapple Gun si fue encontrado
                if (grappleGun != null)
                {
                    grappleGun.SetActive(true);
                    Debug.Log("Grapple Gun activated!");
                }
                else
                {
                    Debug.LogWarning("Grapple Gun object not found or not assigned.");
                }

                // Desactivar el objeto inmediatamente
                gameObject.SetActive(false);
            }
            else
            {
                Debug.LogWarning("No SwingingDone script found on Player");
            }
        }
    }
}
