using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;

    void Start()
    {
        // Mostrar solo el primer panel al inicio
        panel1.SetActive(true);
        panel2.SetActive(false);
    }

    public void NextPanel()
    {
        panel1.SetActive(false);
        panel2.SetActive(true);
    }

    public void PreviousPanel()
    {
        panel1.SetActive(true);
        panel2.SetActive(false);
    }

    public void ExitTutorial()
    {
        SceneManager.LoadScene("MainMenu"); // Cambia al nombre de tu escena de menú
    }
}