using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static UnityEngine.Rendering.DebugUI;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    public Enemy enemy;
    public MatchDetector matchDetector;

    [Header("Player UI")]
    public UnityEngine.UI.Slider playerHealthBar;
    public TextMeshProUGUI playerHealthText;
    public TextMeshProUGUI playerAttackText;
    public TextMeshProUGUI playerShieldText;

    [Header("Enemy UI")]
    public UnityEngine.UI.Slider enemyHealthBar;
    public TextMeshProUGUI enemyHealthText;
    public TextMeshProUGUI enemyAttackText;

    [Header("Game Stats")]
    public TextMeshProUGUI enemiesDefeatedText;
    public TextMeshProUGUI turnText;
    public TextMeshProUGUI movesText;

    void Update()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        // Vida del jugador
        if (playerHealthBar != null)
        {
            playerHealthBar.maxValue = gameManager.playerMaxHealth;
            playerHealthBar.value = gameManager.playerHealth;
        }

        if (playerHealthText != null)
        {
            playerHealthText.text = $"{gameManager.playerHealth} / {gameManager.playerMaxHealth}";
        }

        // Ataque y escudo del jugador
        if (playerAttackText != null)
        {
            playerAttackText.text = $"ATK: {matchDetector.attack}";
        }

        if (playerShieldText != null)
        {
            playerShieldText.text = $"DEF: {matchDetector.shield}";
        }

        // Vida del enemigo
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

        // Estadísticas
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