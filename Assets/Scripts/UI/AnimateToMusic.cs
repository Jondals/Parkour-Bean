using UnityEngine;

public class AnimateToMusic : MonoBehaviour
{
    public AudioSource audioSource;  // El AudioSource con la música
    public RectTransform imageTransform; // El RectTransform de la imagen
    public float scaleMultiplier = 1.0f;  // Multiplicador para la escala
    public float smoothSpeed = 0.1f; // Velocidad de suavizado

    private float[] samples = new float[512]; // Array para almacenar muestras de audio

    void Start()
    {
        // Verifica si el AudioSource está asignado
        if (audioSource == null)
        {
            // Intentar encontrar el AudioSource en la escena
            GameObject audioSourceObject = GameObject.Find("AudioSource");
            if (audioSourceObject != null)
            {
                GameObject musicObject = audioSourceObject.transform.Find("Music")?.gameObject;
                if (musicObject != null)
                {
                    audioSource = musicObject.GetComponent<AudioSource>();
                    if (audioSource == null)
                    {
                        Debug.LogError("El objeto 'Music' no tiene un AudioSource.");
                        enabled = false; // Desactiva el script si no se puede encontrar el AudioSource
                        return;
                    }
                }
                else
                {
                    Debug.LogError("No se encontró el objeto 'Music' dentro del objeto 'AudioSource' en la escena actual.");
                    enabled = false; // Desactiva el script si no se encuentra el objeto 'Music'
                    return;
                }
            }
            else
            {
                Debug.LogError("No se encontró un objeto llamado 'AudioSource' en la escena actual.");
                enabled = false; // Desactiva el script si no se encuentra el objeto 'AudioSource'
                return;
            }
        }

        // Verifica el estado del AudioSource
        if (!audioSource.gameObject.activeSelf)
        {
            Debug.LogWarning("El objeto 'Music' está desactivado. Activándolo...");
            audioSource.gameObject.SetActive(true);
        }

        if (!audioSource.enabled)
        {
            Debug.LogWarning("El AudioSource está desactivado. Activándolo...");
            audioSource.enabled = true;
        }

        if (!audioSource.isPlaying)
        {
            Debug.Log("El AudioSource no está reproduciendo. Iniciando reproducción...");
            audioSource.Play();
        }
    }

    void Update()
    {
        // Verifica si el AudioSource está asignado
        if (audioSource == null)
        {
            Debug.LogWarning("AudioSource no asignado.");
            return;
        }

        // Verifica si el AudioSource está reproduciendo
        if (!audioSource.isPlaying)
        {
            Debug.LogWarning("AudioSource no está reproduciendo.");
            return;
        }

        // Obtener las muestras de audio
        audioSource.GetSpectrumData(samples, 0, FFTWindow.Blackman);

        // Calcular la amplitud promedio
        float sum = 0f;
        for (int i = 0; i < samples.Length; i++)
        {
            sum += samples[i];
        }

        float amplitude = sum / samples.Length; // Promedio de amplitud

        // Escalar la imagen en función de la amplitud
        float targetScale = 1.0f + amplitude * scaleMultiplier;
        Vector3 newScale = new Vector3(targetScale, targetScale, 1.0f);

        // Suavizar la transición de escala
        imageTransform.localScale = Vector3.Lerp(imageTransform.localScale, newScale, smoothSpeed);
    }
}
