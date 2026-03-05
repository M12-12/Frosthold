using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static UnityEngine.Rendering.DebugUI;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{

    public GameManager gameManager;
    public Enemy enemy;
    public MatchDetector matchDetector;

    public UnityEngine.UI.Slider playerHealthBar;
    public TextMeshProUGUI playerHealthText;
    public TextMeshProUGUI playerAttackText;
    public TextMeshProUGUI playerShieldText;

    public UnityEngine.UI.Slider enemyHealthBar;
    public TextMeshProUGUI enemyHealthText;
    public TextMeshProUGUI enemyAttackText;

    public TextMeshProUGUI enemiesDefeatedText;
    public TextMeshProUGUI turnText;
    public TextMeshProUGUI movesText;

    void Update()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        if (playerHealthBar != null)
        {
            playerHealthBar.maxValue = gameManager.playerMaxHealth;
            playerHealthBar.value = gameManager.playerHealth;
        }

        if (playerHealthText != null)
        {
            playerHealthText.text = $"{gameManager.playerHealth} / {gameManager.playerMaxHealth}";
        }

        if (playerAttackText != null)
        {
            playerAttackText.text = $"ATK: {matchDetector.attack}";
        }

        if (playerShieldText != null)
        {
            playerShieldText.text = $"DEF: {matchDetector.shield}";
        }

        if (enemy != null)
        {
            if (enemyHealthBar != null)
            {
                enemyHealthBar.maxValue = enemy.maxHealth;
                enemyHealthBar.value = enemy.currentHealth;
            }

            if (enemyHealthText != null)
            {
                enemyHealthText.text = $"{enemy.currentHealth} / {enemy.maxHealth}";
            }

            if (enemyAttackText != null)
            {
                enemyAttackText.text = $"ATK: {enemy.attackPower}";
            }
        }

        if (enemiesDefeatedText != null)
        {
            enemiesDefeatedText.text = $"Enemigos: {gameManager.enemiesDefeated}";
        }

        if (turnText != null)
        {
            turnText.text = $"Turno: {gameManager.turns}";
        }

        if (movesText != null) 
        {
            movesText.text = $"Movimiento: {gameManager.move}/3";
        }
    }
}