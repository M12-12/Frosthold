using UnityEngine;
using UnityEngine.SceneManagement;

public class LogueadoMenu : MonoBehaviour
{
    public void PlayGame()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        SceneManager.LoadScene("Game");
    }

    public void Historial()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        SceneManager.LoadScene("Historial");
    }

    public void Rankings()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        SceneManager.LoadScene("Rankings");
    }

    public void QuitGame()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        SceneManager.LoadScene("MainMenu");
    }
}