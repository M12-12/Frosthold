using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string enemyName = "Enemigo";
    public int maxHealth = 5;
    public int currentHealth;
    public int attackPower = 1;

    void Start()
    {
        currentHealth = maxHealth;
    }

    // Recibe daño, devuelve el daño que realmente se aplica
    public int TakeDamage(int damage)
    {
        int damageTaken = Mathf.Max(damage, 0);
        currentHealth -= damageTaken;
        if (currentHealth < 0) currentHealth = 0;

        Debug.Log($"{enemyName} recibe {damageTaken} de daño. HP actual: {currentHealth}");
        return damageTaken;
    }

    // Ataca al jugador
    public int AttackPlayer()
    {
        Debug.Log($"{enemyName} ataca con {attackPower} de daño");
        return attackPower;
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    public void ResetEnemy()
    {
        currentHealth = maxHealth;
        Debug.Log($"{enemyName} reaparece con {currentHealth} de vida");
    }
}
