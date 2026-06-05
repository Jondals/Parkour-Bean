using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("----------- Audio Sources  -----------")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("----------- Audio Mixer  -----------")]
    public AudioMixer audioMixer;

    [Header("----------- Music Clips -----------")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip tutorialMusic;

    [Header("----------- SFX Clips -----------")]
    public AudioClip deathSound;
    public AudioClip checkpointSound;
    public AudioClip powerUpSound;

    [Header("Logo Animation")]
    public RectTransform logoTransform; // El RectTransform del logo
    public float scaleMultiplier = 1.0f;  // Multiplicador para la escala del logo
    public float smoothSpeed = 0.1f; // Velocidad de suavizado para la escala

    private const string MasterVolumeKey = "MasterVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";

    private float[] samples = new float[512]; // Array para almacenar muestras de audio

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // No destruir al cambiar de escena
        }
        else
        {
            Destroy(gameObject); // Destruir duplicados
            return;
        }

        // Cargar los volúmenes guardados al iniciar
        LoadVolumeSettings();

        // Suscribirse al evento de carga de escena
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        musicSource.loop = true; // Repetir música
    }

    private void Update()
    {
        // Verificar si el AudioSource está asignado y reproduciendo
        if (musicSource != null && musicSource.isPlaying)
        {
            // Obtener las muestras de audio del AudioSource
            musicSource.GetSpectrumData(samples, 0, FFTWindow.Blackman);

            // Calcular la amplitud promedio
            float sum = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                sum += samples[i];
            }

            float amplitude = sum / samples.Length; // Promedio de amplitud

            // Escalar el logo en función de la amplitud
            AnimateLogo(amplitude);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Cambiar la música según la escena
        switch (scene.name)
        {
            case "Menu":
                PlayMusic(menuMusic);
                AssignLogoTransform(); // Asignar el RectTransform del logo solo en la escena "Menu"
                break;
            case "Prototipe_Map": // Asegúrate de que este nombre coincida con el nombre real de la escena
                PlayMusic(gameMusic);
                break;
            case "Tutorial":
                PlayMusic(tutorialMusic);
                break;
            default:
                Debug.LogWarning("Escena no configurada para música: " + scene.name);
                break;
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip != null)
        {
            if (musicSource.clip != clip)
            {
                musicSource.clip = clip;
            }

            if (!musicSource.isPlaying)
            {
                musicSource.Play();
                Debug.Log("Reproduciendo música: " + clip.name);
            }
        }
        else
        {
            Debug.LogWarning("No se asignó ningún clip de música.");
        }
    }

    public void StopMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning("Clip de SFX o SFX source no asignado.");
        }
    }

    public void SetMasterVolume(float value)
    {
        if (audioMixer != null)
        {
            audioMixer.SetFloat("MasterVolume", Mathf.Log10(value) * 20);
            PlayerPrefs.SetFloat(MasterVolumeKey, value); // Guardar en PlayerPrefs
        }
        else
        {
            Debug.LogWarning("AudioMixer no asignado.");
        }
    }

    public void SetMusicVolume(float value)
    {
        if (audioMixer != null)
        {
            audioMixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20);
            PlayerPrefs.SetFloat(MusicVolumeKey, value); // Guardar en PlayerPrefs
        }
        else
        {
            Debug.LogWarning("AudioMixer no asignado.");
        }
    }

    public void SetSFXVolume(float value)
    {
        if (audioMixer != null)
        {
            audioMixer.SetFloat("SFXVolume", Mathf.Log10(value) * 20);
            PlayerPrefs.SetFloat(SFXVolumeKey, value); // Guardar en PlayerPrefs
        }
        else
        {
            Debug.LogWarning("AudioMixer no asignado.");
        }
    }

    private void LoadVolumeSettings()
    {
        // Cargar los volúmenes guardados
        float masterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        float musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        float sfxVolume = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);

        SetMasterVolume(masterVolume);
        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
    }

    public void PlayCheckpointSound()
    {
        PlaySFX(checkpointSound);
    }

    public void PlayDeathSound()
    {
        PlaySFX(deathSound);
    }

    public void PlayPowerUpSound()
    {
        PlaySFX(powerUpSound);
    }

    // Métodos para pausar y reanudar la música
    public void PauseMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Pause();
            Debug.Log("Música pausada.");
        }
    }

    public void ResumeMusic()
    {
        if (musicSource != null && !musicSource.isPlaying && musicSource.clip != null)
        {
            musicSource.UnPause();
            Debug.Log("Música reanudada.");
        }
    }

    // Método para animar el logo basado en la amplitud de la música
    private void AnimateLogo(float amplitude)
    {
        if (logoTransform != null)
        {
            float targetScale = 1.0f + amplitude * scaleMultiplier;
            Vector3 newScale = new Vector3(targetScale, targetScale, 1.0f);

            logoTransform.localScale = Vector3.Lerp(logoTransform.localScale, newScale, smoothSpeed);
        }
        else
        {
            //Debug.LogWarning("LogoTransform no asignado.");
        }
    }

    // Método para asignar el RectTransform del logo desde la ruta especificada
    private void AssignLogoTransform()
    {
        Transform canvasMenu = GameObject.Find("CanvasMenu")?.transform;
        if (canvasMenu != null)
        {
            Transform menu = canvasMenu.Find("Menu");
            if (menu != null)
            {
                Transform logo = menu.Find("Logo");
                if (logo != null)
                {
                    logoTransform = logo.GetComponent<RectTransform>();
                    if (logoTransform != null)
                    {
                        Debug.Log("LogoTransform asignado correctamente.");
                    }
                    else
                    {
                        Debug.LogWarning("No se encontró el RectTransform del logo.");
                    }
                }
                else
                {
                    Debug.LogWarning("No se encontró el objeto Logo en la jerarquía.");
                }
            }
            else
            {
                Debug.LogWarning("No se encontró el objeto Menu en la jerarquía.");
            }
        }
        else
        {
            Debug.LogWarning("No se encontró el objeto CanvasMenu en la jerarquía.");
        }
    }
}
