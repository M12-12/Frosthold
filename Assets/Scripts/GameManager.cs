using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public BoardManager boardManager;
    public MatchDetector matchDetector;
    public CursorController cursorController;
    public Enemy enemy;
    public CombatVisualizer combatVisualizer; 

    [Header("Jugador")]
    public int playerMaxHealth = 25;
    public int playerHealth;

    [Header("Estadísticas")]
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

        // Resetear ataque y defensa antes del primer check
        matchDetector.attack = 0;
        matchDetector.shield = 0;

        boardManager.GenerateInitialBoard();
        waitingBeforeMatch = true;
        waitTime = 2f;

        move = 0;
        turns++;
        start = true;
        isProcessingMatches = false;
        isProcessingCombat = false;

        Debug.Log($"Juego listo. Vida jugador: {playerHealth}, Vida enemigo: {enemy.currentHealth}, Enemigos derrotados: {enemiesDefeated}");
    }

    void Update()
    {
        // Espera antes de procesar los matches iniciales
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

        // NUEVO: Esperar mientras se muestra el combate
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

        // Espera a que terminen los matches
        if (isProcessingMatches)
        {
            if (!matchDetector.HasMatches())
            {
                isProcessingMatches = false;
                Debug.Log("Matches procesados");
            }
            return;
        }

        // Botón manual para terminar turno
        if (Input.GetKeyDown(KeyCode.N))
        {
            EndTurnButton();
        }

        // Detectar movimientos del jugador
        if (move < 3 && cursorController.SendMoveCheck())
        {
            move++;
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

        // --- Ataque y defensa ---
        int playerAttack = matchDetector.attack;
        int playerShield = matchDetector.shield;
        int enemyAttack = enemy.AttackPlayer();

        // NUEVO: Mostrar secuencia de combate visual
        if (combatVisualizer != null)
        {
            isProcessingCombat = true;
            StartCoroutine(combatVisualizer.ShowCombatSequence(playerAttack, playerShield, enemyAttack));
        }
        else
        {
            // Si no hay visualizador, aplicar daño directamente (modo antiguo)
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
        // Reiniciar ataque y defensa
        matchDetector.attack = 0;
        matchDetector.shield = 0;

        if (enemy != null && enemy.IsDead())
        {
            enemiesDefeated++;

            Debug.Log($"¡Enemigo derrotado! Total enemigos derrotados: {enemiesDefeated}");

            // Hacer enemigo más fuerte
            enemy.maxHealth += 2;
            enemy.attackPower += 1;
            enemy.ResetEnemy();
        }

        // --- Inicializar nuevo turno si el jugador sigue vivo ---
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

                GameOverUI gameOverUI = FindFirstObjectByType<GameOverUI>();
                if (gameOverUI != null)
                {
                    gameOverUI.UpdateStats(enemiesDefeated, turns);
                }

                PlayerPrefs.SetInt("EnemiesDefeated", enemiesDefeated);
                PlayerPrefs.SetInt("Turns", turns);

                // Cargar la escena GameOver
                SceneManager.LoadScene("GameOver");
            }
        }
    }

    public void EndTurnButton()
    {
        if (!start) return;
        EndTurn();
    }
}