using System.Collections;
using UnityEngine;
using TMPro;

public class CombatVisualizer : MonoBehaviour
{

    public GameManager gameManager;
    public Enemy enemy;

    public GameObject damageNumberPrefab;
    public Transform playerDamageSpawn;
    public Transform enemyDamageSpawn;

    public float delayBetweenActions = 1f;
    public float damageNumberDuration = 1.5f;

    private bool isShowingCombat = false;

    void Start()
    {
        if (damageNumberPrefab == null)
            Debug.LogError("CombatVisualizer: damageNumberPrefab no asignado!");
        if (playerDamageSpawn == null)
            Debug.LogError("CombatVisualizer: playerDamageSpawn no asignado!");
        if (enemyDamageSpawn == null)
            Debug.LogError("CombatVisualizer: enemyDamageSpawn no asignado!");
    }

    public IEnumerator ShowCombatSequence(int playerAttack, int playerShield, int enemyAttack)
    {
        isShowingCombat = true;

        yield return new WaitForSeconds(0.5f);

        if (playerAttack > 0 && enemy != null)
        {
            int damageDealt = enemy.TakeDamage(playerAttack);

            if (damageDealt > 0)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayAttack();
                }
                SpawnDamageNumber(damageDealt, enemyDamageSpawn, Color.red);
            }
        }

        yield return new WaitForSeconds(delayBetweenActions);

        
        int damageToPlayer = Mathf.Max(enemyAttack - playerShield, 0);
        int blockedDamage = enemyAttack - damageToPlayer;

        gameManager.playerHealth -= damageToPlayer;
        if (gameManager.playerHealth < 0)
            gameManager.playerHealth = 0;

        if (blockedDamage > 0)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBlockDamage();
            }
            SpawnDamageNumber(blockedDamage, playerDamageSpawn, new Color(0.3f, 0.7f, 1f));
            yield return new WaitForSeconds(0.8f);
        }

        if (damageToPlayer > 0)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayTakeDamage();
            }
            SpawnDamageNumber(damageToPlayer, playerDamageSpawn, Color.red);
        }

        yield return new WaitForSeconds(delayBetweenActions);

        isShowingCombat = false;
    }

    void SpawnDamageNumber(int damage, Transform spawnPoint, Color color, string prefix = "")
    {
        if (damageNumberPrefab == null || spawnPoint == null)
        {
            Debug.LogError("CombatVisualizer: Prefab o spawn point es null");
            return;
        }

        Vector3 spawnPos = spawnPoint.position;
        GameObject damageObj = Instantiate(damageNumberPrefab, spawnPos, Quaternion.identity);

        TextMeshPro damageText = damageObj.GetComponent<TextMeshPro>();
        if (damageText == null)
        {
            damageText = damageObj.GetComponentInChildren<TextMeshPro>();
        }

        if (damageText != null)
        {
            string text = prefix != "" ? $"{prefix}\n{damage}" : damage.ToString();
            damageText.text = text;
            damageText.color = color;
            damageText.fontSize = 8;
            damageText.fontStyle = FontStyles.Bold;
            damageText.alignment = TextAlignmentOptions.Center;

            MeshRenderer meshRenderer = damageObj.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.sortingOrder = 100;
            }

            Debug.Log($"[CombatVisualizer] Número spawneado: '{text}' en {spawnPos}");
        }
        else
        {
            Debug.LogError("[CombatVisualizer] No se encontró TextMeshPro 3D en el prefab!");
            Destroy(damageObj);
            return;
        }

        StartCoroutine(AnimateDamageNumber(damageObj, damageText));
    }

    IEnumerator AnimateDamageNumber(GameObject damageObj, TextMeshPro text)
    {
        float elapsed = 0f;
        Vector3 startPos = damageObj.transform.position;
        Vector3 endPos = startPos + new Vector3(0, 3f, 0);

        Vector3 startScale = Vector3.one * 0.5f;
        Vector3 maxScale = Vector3.one * 2f;
        Vector3 endScale = Vector3.one * 1.5f;

        Color originalColor = text.color;

        while (elapsed < damageNumberDuration)
        {
            if (damageObj == null) yield break;

            elapsed += Time.deltaTime;
            float t = elapsed / damageNumberDuration;

            damageObj.transform.position = Vector3.Lerp(startPos, endPos, t);

            if (t < 0.2f)
            {
                damageObj.transform.localScale = Vector3.Lerp(startScale, maxScale, t / 0.2f);
            }
            else if (t < 0.4f)
            {
                damageObj.transform.localScale = Vector3.Lerp(maxScale, endScale, (t - 0.2f) / 0.2f);
            }

            if (t > 0.5f)
            {
                float alpha = 1f - ((t - 0.5f) / 0.5f);
                Color newColor = originalColor;
                newColor.a = alpha;
                text.color = newColor;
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