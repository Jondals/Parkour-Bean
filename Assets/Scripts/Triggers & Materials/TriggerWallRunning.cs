using UnityEngine;

public class TriggerWallRunning : MonoBehaviour
{
    public float rotationSpeed = 100f; // Velocidad de rotación configurable
    public Transform canvasTransform; // Transform del Canvas para mantenerlo estático
    public WallRunning scriptToActivate; // Referencia pública al script que se desea activar
    public AudioClip activationSound; // Clip de sonido para reproducir

    private Quaternion initialCanvasRotation;
    private AudioManager audioManager; // Referencia al AudioManager

    void Start()
    {
        if (canvasTransform == null)
        {
            //Debug.LogWarning("CanvasTransform is not assigned.");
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
        // Verifica si el objeto que entra en el trigger es el objeto hijo dentro del personaje
        if (other.CompareTag("PlayerObj"))
        {
            // Obtén el componente WallRunning del objeto Player
            WallRunning wallRunningScript = other.GetComponentInParent<WallRunning>();

            // Si el componente existe, actívalo
            if (wallRunningScript != null)
            {
                wallRunningScript.enabled = true;
                Debug.Log("WallRunning script activated!");

                // Reproduce el sonido si se ha asignado un clip
                if (audioManager != null && activationSound != null)
                {
                    audioManager.PlaySFX(activationSound);
                    Debug.Log("Playing sound: " + activationSound.name);
                }
                else
                {
                    Debug.LogWarning("AudioManager or activationSound is not assigned.");
                }

                // Desactivar el objeto inmediatamente
                gameObject.SetActive(false);
            }
            else
            {
                Debug.LogWarning("No WallRunning script found on Player");
            }
        }
    }
}
