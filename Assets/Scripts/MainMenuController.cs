using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Método para iniciar el juego, cargando la escene Game al pulsar Jugar
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    // Método para salir del juego, cerrando la aplicación al pulsar Salir
    public void QuitGame()
    {
        Application.Quit();
    }
}
