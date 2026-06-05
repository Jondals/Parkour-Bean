using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicSyncGlow : MonoBehaviour
{
    public Material glowMaterial;
    public float maxGlowStrength = 5.0f; // Intensidad máxima del glow
    public float minGlowStrength = 0.5f; // Intensidad mínima del glow
    public float sensitivity = 10.0f; // Sensibilidad de la animación del glow

    private AudioSource audioSource;
    private float[] samples = new float[256];

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        audioSource.GetSpectrumData(samples, 0, FFTWindow.Rectangular);
        float sum = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            sum += samples[i];
        }

        float average = sum / samples.Length;
        float glowStrength = Mathf.Lerp(minGlowStrength, maxGlowStrength, average * sensitivity);
        glowMaterial.SetFloat("_GlowStrength", glowStrength);
    }
}
