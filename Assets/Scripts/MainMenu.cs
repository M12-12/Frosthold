using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    // Cargar la escena de juego
    public void PlayGame()
    {
        SceneManager.LoadScene("Game"); 
    }

    // Cargar la escena del tutorial
    public void Tutorial()
    {
        SceneManager.LoadScene("Tutorial");
    }

    // Salir del juego
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Salir del juego");
    }
}