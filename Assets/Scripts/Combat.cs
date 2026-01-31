using System.Collections;
using UnityEngine;
using TMPro;

public class CombatVisualizer : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    public Enemy enemy;

    [Header("Damage Numbers")]
    public GameObject damageNumberPrefab;
    public Transform playerDamageSpawn;
    public Transform enemyDamageSpawn;

    [Header("Animation Settings")]
    public float delayBetweenActions = 1f;
    public float damageNumberDuration = 1.5f;

    private bool isShowingCombat = false;

    void Start()
    {
        // Debug para verificar referencias
        if (damageNumberPrefab == null)
            Debug.LogError("CombatVisualizer: damageNumberPrefab no asignado!");
        if (playerDamageSpawn == null)
            Debug.LogError("CombatVisualizer: playerDamageSpawn no asignado!");
        if (enemyDamageSpawn == null)
            Debug.LogError("CombatVisualizer: enemyDamageSpawn no asignado!");
    }

    // Mostrar secuencia de combate simplificada
    public IEnumerator ShowCombatSequence(int playerAttack, int playerShield, int enemyAttack)
    {
        isShowingCombat = true;

        Debug.Log($"[CombatVisualizer] Iniciando secuencia - Attack: {playerAttack}, Shield: {playerShield}, Enemy Attack: {enemyAttack}");

        // Pequeña pausa antes de empezar
        yield return new WaitForSeconds(0.5f);

        // Paso 1: Mostrar ataque del jugador
        if (playerAttack > 0 && enemy != null)
        {
            int damageDealt = enemy.TakeDamage(playerAttack);

            Debug.Log($"[CombatVisualizer] Jugador hace {damageDealt} de daño");

            if (damageDealt > 0)
            {
                SpawnDamageNumber(damageDealt, enemyDamageSpawn, Color.red);
            }
        }

        yield return new WaitForSeconds(delayBetweenActions);

        // Paso 2: Mostrar ataque del enemigo
        int damageToPlayer = Mathf.Max(enemyAttack - playerShield, 0);
        int blockedDamage = enemyAttack - damageToPlayer;

        Debug.Log($"[CombatVisualizer] Enemigo ataca - Bloqueado: {blockedDamage}, Daño: {damageToPlayer}");

        // Aplicar daño al jugador
        gameManager.playerHealth -= damageToPlayer;
        if (gameManager.playerHealth < 0)
            gameManager.playerHealth = 0;

        // Mostrar números de daño/bloqueo
        if (blockedDamage > 0)
        {
            SpawnDamageNumber(blockedDamage, playerDamageSpawn, new Color(0.3f, 0.7f, 1f), "BLOQUEADO");
            yield return new WaitForSeconds(0.3f);
        }

        if (damageToPlayer > 0)
        {
            SpawnDamageNumber(damageToPlayer, playerDamageSpawn, Color.red);
        }

        yield return new WaitForSeconds(delayBetweenActions);

        isShowingCombat = false;
        Debug.Log("[CombatVisualizer] Secuencia completada");
    }

    // Crear número de daño flotante
    void SpawnDamageNumber(int damage, Transform spawnPoint, Color color, string prefix = "")
    {
        if (damageNumberPrefab == null)
        {
            Debug.LogError("CombatVisualizer: No se puede crear número de daño - prefab es null");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogError("CombatVisualizer: No se puede crear número de daño - spawnPoint es null");
            return;
        }

        Vector3 spawnPos = spawnPoint.position;
        Debug.Log($"[CombatVisualizer] Spawneando número {damage} en posición {spawnPos}");

        GameObject damageObj = Instantiate(damageNumberPrefab, spawnPos, Quaternion.identity);

        // Buscar TextMeshPro en el objeto o sus hijos
        TextMeshProUGUI damageText = damageObj.GetComponent<TextMeshProUGUI>();
        if (damageText == null)
        {
            damageText = damageObj.GetComponentInChildren<TextMeshProUGUI>();
        }

        if (damageText != null)
        {
            string text = prefix != "" ? $"{prefix}\n{damage}" : $"{damage}";
            damageText.text = text;
            damageText.color = color;
            damageText.fontSize = 60;
            damageText.fontStyle = FontStyles.Bold;
            damageText.alignment = TextAlignmentOptions.Center;

            Debug.Log($"[CombatVisualizer] Texto configurado: '{text}'");
        }
        else
        {
            Debug.LogError("CombatVisualizer: No se encontró componente TextMeshProUGUI en el prefab!");
        }

        // Animar número flotante
        StartCoroutine(AnimateDamageNumber(damageObj));
    }

    IEnumerator AnimateDamageNumber(GameObject damageObj)
    {
        float elapsed = 0f;
        Vector3 startPos = damageObj.transform.position;
        Vector3 endPos = startPos + new Vector3(0, 2f, 0);

        TextMeshProUGUI text = damageObj.GetComponent<TextMeshProUGUI>();
        if (text == null)
        {
            text = damageObj.GetComponentInChildren<TextMeshProUGUI>();
        }

        // Escalar desde pequeño a grande y luego normal
        Vector3 startScale = Vector3.zero;
        Vector3 maxScale = Vector3.one * 1.3f;
        Vector3 endScale = Vector3.one;

        while (elapsed < damageNumberDuration)
        {
            if (damageObj == null) yield break;

            elapsed += Time.deltaTime;
            float t = elapsed / damageNumberDuration;

            // Mover hacia arriba
            damageObj.transform.position = Vector3.Lerp(startPos, endPos, t);

            // Escalar con efecto de "pop"
            if (t < 0.2f)
            {
                damageObj.transform.localScale = Vector3.Lerp(startScale, maxScale, t / 0.2f);
            }
            else if (t < 0.4f)
            {
                damageObj.transform.localScale = Vector3.Lerp(maxScale, endScale, (t - 0.2f) / 0.2f);
            }

            // Fade out en la segunda mitad
            if (text != null && t > 0.5f)
            {
                Color color = text.color;
                color.a = 1f - ((t - 0.5f) / 0.5f);
                text.color = color;
            }

            yield return null;
        }

        if (damageObj != null)
        {
            Destroy(damageObj);
        }
    }

    public bool IsShowingCombat()
    {
        return isShowingCombat;
    }
}