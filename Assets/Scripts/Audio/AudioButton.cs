using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSound : MonoBehaviour, IPointerEnterHandler
{
    public AudioSource audioSource;  // El componente AudioSource

    // Método que se llama cuando el puntero entra en el área del botón
    public void OnPointerEnter(PointerEventData eventData)
    {
        //Debug.Log("Pointer entered the button area");
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();  // Reproduce el sonido
        }
    }
}
