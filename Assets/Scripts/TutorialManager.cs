using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;

    void Start()
    {
        panel1.SetActive(true);
        panel2.SetActive(false);
    }

    public void NextPanel()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        panel1.SetActive(false);
        panel2.SetActive(true);
    }

    public void PreviousPanel()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        panel1.SetActive(true);
        panel2.SetActive(false);
    }

    public void ExitTutorial()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        SceneManager.LoadScene("MainMenu");
    }
}