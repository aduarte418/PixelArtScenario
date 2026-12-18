
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    public GameObject pausePanel;
    // Actualizar estado del juego. Si se pulsa Escape, pausar el juego o reanudarlo si está en pausa.
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausePanel.activeSelf)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // Pausar el juego parando velocidad de ejecución
    public void PauseGame()
    {
        Debug.Log("PauseGame ejecutado");
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Reanudar el juego restaurando la velocidad de ejecución
    public void ResumeGame()
    {
        Debug.Log("ResumeGame ejecutado");
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // Reiniciar el nivel cargando de nuevo la escena GameScene
    public void RestartLevel()
    {
        Debug.Log("RestartLevel ejecutado");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Volver al menú principal cargando la escena MainMenu
    public void MainMenu()
    {
        Debug.Log("MainMenu ejecutado");
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}

