using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public BoardManager boardManager;
    public MatchDetector matchDetector;
    public CursorController cursorController;
    public Enemy enemy;
    public CombatVisualizer combatVisualizer;

    public int playerMaxHealth = 25;
    public int playerHealth;

    public int enemiesDefeated = 0;
    public int move = 0;
    public int turns = 0;
    public bool start = false;
    private bool waitingBeforeMatch = false;
    private float waitTime = 0f;

    private bool isProcessingMatches = false;
    private bool isProcessingCombat = false;

    void Start()
    {
        playerHealth = playerMaxHealth;
        enemiesDefeated = 0;
        InitializeGame();
    }

    void InitializeGame()
    {
        Debug.Log("=== Inicializando juego ===");

        matchDetector.attack = 0;
        matchDetector.shield = 0;

        boardManager.GenerateInitialBoard();
        waitingBeforeMatch = true;
        waitTime = 2f;

        move = 0;
        turns++;

        if (GameStatsTracker.Instance != null)
        {
            GameStatsTracker.Instance.RegisterTurn();
        }

        start = true;
        isProcessingMatches = false;
        isProcessingCombat = false;

        Debug.Log($"Juego listo. Vida jugador: {playerHealth}, Vida enemigo: {enemy.currentHealth}, Enemigos derrotados: {enemiesDefeated}");
    }

    void Update()
    {
        if (waitingBeforeMatch)
        {
            waitTime -= Time.deltaTime;
            if (waitTime <= 0f)
            {
                waitingBeforeMatch = false;
                matchDetector.ProcessMatchCascade();
                Debug.Log("Matches iniciales procesados después de la espera");
            }
            return;
        }

        if (isProcessingCombat)
        {
            if (combatVisualizer != null && !combatVisualizer.IsShowingCombat())
            {
                isProcessingCombat = false;
                FinishTurn();
            }
            return;
        }

        if (!start) return;

        if (isProcessingMatches)
        {
            if (!matchDetector.HasMatches())
            {
                isProcessingMatches = false;
                Debug.Log("Matches procesados");
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.N))
        {
            EndTurnButton();
        }

        if (move < 3 && cursorController.SendMoveCheck())
        {
            move++;

            if (GameStatsTracker.Instance != null)
            {
                GameStatsTracker.Instance.RegisterMovement();
            }

            Debug.Log($"Movimiento {move}");

            matchDetector.ProcessMatchCascade();
            isProcessingMatches = true;

            cursorController.SendMoves(false);
        }
        else if (move >= 3)
        {
            EndTurn();
        }
    }

    void EndTurn()
    {
        start = false;
        cursorController.SendMoves(false);

        Debug.Log("=== Fin del turno ===");

        int playerAttack = matchDetector.attack;
        int playerShield = matchDetector.shield;
        int enemyAttack = enemy.AttackPlayer();

        if (GameStatsTracker.Instance != null)
        {
            if (playerAttack > 0)
            {
                GameStatsTracker.Instance.RegisterAttack(playerAttack);
            }
            if (playerShield > 0)
            {
                GameStatsTracker.Instance.RegisterDefense(playerShield);
            }
        }

        if (combatVisualizer != null)
        {
            isProcessingCombat = true;
            StartCoroutine(combatVisualizer.ShowCombatSequence(playerAttack, playerShield, enemyAttack));
        }
        else
        {
            ApplyDamageDirectly(playerAttack, playerShield, enemyAttack);
            FinishTurn();
        }
    }

    void ApplyDamageDirectly(int playerAttack, int playerShield, int enemyAttack)
    {
        if (enemy != null)
        {
            enemy.TakeDamage(playerAttack);
        }

        int damageToPlayer = Mathf.Max(enemyAttack - playerShield, 0);
        playerHealth -= damageToPlayer;
        if (playerHealth < 0) playerHealth = 0;

        Debug.Log($"Jugador recibe {damageToPlayer} de daño tras escudo ({playerShield}). Vida actual: {playerHealth}");
    }

    void FinishTurn()
    {
        matchDetector.attack = 0;
        matchDetector.shield = 0;

        if (enemy != null && enemy.IsDead())
        {
            enemiesDefeated++;

            if (GameStatsTracker.Instance != null)
            {
                GameStatsTracker.Instance.RegisterEnemyDefeated();
            }

            Debug.Log($"¡Enemigo derrotado! Total enemigos derrotados: {enemiesDefeated}");

            enemy.maxHealth += 2;
            enemy.attackPower += 1;
            enemy.ResetEnemy();
        }

        if (playerHealth > 0)
        {
            move = 0;
            boardManager.ClearBoard();
            InitializeGame();
            Debug.Log("Nuevo turno iniciado");
        }
        else
        {
            if (playerHealth <= 0)
            {
                Debug.Log($"¡Has sido derrotado! Enemigos derrotados en total: {enemiesDefeated}");

                if (GameStatsTracker.Instance != null)
                {
                    GameStatsTracker.Instance.PrintStats();
                    GameStatsTracker.Instance.SendDataToServer();
                }

                GameOverUI gameOverUI = FindFirstObjectByType<GameOverUI>();
                if (gameOverUI != null)
                {
                    gameOverUI.UpdateStats(enemiesDefeated, turns);
                }

                PlayerPrefs.SetInt("EnemiesDefeated", enemiesDefeated);
                PlayerPrefs.SetInt("Turns", turns);

                Invoke(nameof(LoadGameOverScene), 1f);
            }
        }
    }

    void LoadGameOverScene()
    {
        SceneManager.LoadScene("GameOver");
    }

    public void EndTurnButton()
    {
        if (!start) return;
        EndTurn();
    }

    public bool IsWaitingBeforeMatch()
    {
        return waitingBeforeMatch;
    }

    public bool IsProcessingMatches()
    {
        return isProcessingMatches;
    }
}
