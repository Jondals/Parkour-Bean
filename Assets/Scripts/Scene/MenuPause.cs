using UnityEngine;

public class MenuPause : MonoBehaviour
{
    public GameObject pauseMenuUI;
    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; // Reanudar el tiempo del juego

        // Reanudar la música
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResumeMusic();
        }

        Cursor.lockState = CursorLockMode.Locked; // Bloquear cursor
        Cursor.visible = false; // Ocultar cursor
        isPaused = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // Detener el tiempo del juego

        // Pausar la música
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PauseMusic();
        }

        Cursor.lockState = CursorLockMode.None; // Desbloquear cursor
        Cursor.visible = true; // Mostrar cursor
        isPaused = true;
    }
}
