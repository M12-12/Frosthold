using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public TextMeshProUGUI enemiesDefeatedText;
    public TextMeshProUGUI turnsText;

    public int enemiesDefeated;
    public int turns;

    void Start()
    {
        enemiesDefeated = PlayerPrefs.GetInt("EnemiesDefeated", 0);
        turns = PlayerPrefs.GetInt("Turns", 0);
        UpdateStatsUI();
    }

    public void UpdateStats(int defeated, int turnCount)
    {
        enemiesDefeated = defeated;
        turns = turnCount;
        UpdateStatsUI();
    }

    void UpdateStatsUI()
    {
        if (enemiesDefeatedText != null)
            enemiesDefeatedText.text = $"Enemigos derrotados: {enemiesDefeated}";

        if (turnsText != null)
            turnsText.text = $"Turnos: {turns}";
    }

    // Botón para volver al menú principal
    public void GoToMainMenu()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("MainMenu");
    }
}