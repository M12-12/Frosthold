using System.Collections.Generic;
using UnityEngine;

public class GameStatsTracker : MonoBehaviour
{
    public static GameStatsTracker Instance { get; private set; }

    public int totalTurnos = 0;
    public int totalEnemigosEliminados = 0;
    public int totalMovimientos = 0;
    public int totalAtaques = 0;
    public int totalDefensas = 0;
    public int totalAtaque = 0;
    public int totalDefensa = 0;

    public Dictionary<string, UnidadStats> unidadesStats = new Dictionary<string, UnidadStats>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InitializeUnitStats();
    }

    void InitializeUnitStats()
    {
        unidadesStats["Knight"] = new UnidadStats();
        unidadesStats["Archer"] = new UnidadStats();
        unidadesStats["Mage"] = new UnidadStats();
    }

    #region Registro de Eventos

    public void RegisterTurn()
    {
        totalTurnos++;
        Debug.Log($"[Stats] Turno registrado: {totalTurnos}");
    }

    public void RegisterEnemyDefeated()
    {
        totalEnemigosEliminados++;
        Debug.Log($"[Stats] Enemigo derrotado: {totalEnemigosEliminados}");
    }

    public void RegisterMovement()
    {
        totalMovimientos++;
    }

    public void RegisterAttack(int damage)
    {
        totalAtaques++;
        totalAtaque += damage;
    }

    public void RegisterDefense(int shield)
    {
        totalDefensas++;
        totalDefensa += shield;
    }

    public void RegisterPieceMoved(PieceType pieceType)
    {
        string unitName = GetUnitName(pieceType);
        if (!string.IsNullOrEmpty(unitName) && unidadesStats.ContainsKey(unitName))
        {
            unidadesStats[unitName].cantidadMovida++;
        }
    }

    public void RegisterPieceDeleted(PieceType pieceType)
    {
        string unitName = GetUnitName(pieceType);
        if (!string.IsNullOrEmpty(unitName) && unidadesStats.ContainsKey(unitName))
        {
            unidadesStats[unitName].cantidadEliminada++;
        }
    }

    #endregion

    #region Envío de Datos

    public void SendDataToServer()
    {
        if (!FrostholdAPIManager.Instance.isLoggedIn)
        {
            Debug.LogWarning("[Stats] No se pueden enviar datos - Usuario no autenticado");
            return;
        }

        Debug.Log("[Stats] Enviando datos al servidor...");
        Debug.Log($"Turnos: {totalTurnos}, Enemigos: {totalEnemigosEliminados}, Movimientos: {totalMovimientos}");
        Debug.Log($"Ataques: {totalAtaques}, Defensas: {totalDefensas}");

        StartCoroutine(FrostholdAPIManager.Instance.SaveGameData(
            totalTurnos,
            totalEnemigosEliminados,
            totalMovimientos,
            totalAtaques,
            totalDefensas,
            totalAtaque,
            totalDefensa,
            unidadesStats,
            OnDataSent
        ));
    }

    void OnDataSent(bool success, string message)
    {
        if (success)
        {
            Debug.Log($"[Stats] ✓ Datos enviados exitosamente: {message}");
        }
        else
        {
            Debug.LogError($"[Stats] ✗ Error al enviar datos: {message}");
        }
    }

    #endregion

    #region Utilidades

    string GetUnitName(PieceType pieceType)
    {
        switch (pieceType)
        {
            case PieceType.Knight: return "Knight";
            case PieceType.Archer: return "Archer";
            case PieceType.Mage: return "Mage";
            default: return null;
        }
    }

    public void ResetStats()
    {
        totalTurnos = 0;
        totalEnemigosEliminados = 0;
        totalMovimientos = 0;
        totalAtaques = 0;
        totalDefensas = 0;
        totalAtaque = 0;
        totalDefensa = 0;

        foreach (var kvp in unidadesStats)
        {
            kvp.Value.cantidadMovida = 0;
            kvp.Value.cantidadEliminada = 0;
        }

        Debug.Log("[Stats] Estadísticas reseteadas");
    }

    public void PrintStats()
    {
        Debug.Log("=== ESTADÍSTICAS DE LA PARTIDA ===");
        Debug.Log($"Turnos: {totalTurnos}");
        Debug.Log($"Enemigos derrotados: {totalEnemigosEliminados}");
        Debug.Log($"Movimientos totales: {totalMovimientos}");
        Debug.Log($"Ataques realizados: {totalAtaques} (Daño total: {totalAtaque})");
        Debug.Log($"Defensas realizadas: {totalDefensas} (Bloqueo total: {totalDefensa})");
        Debug.Log("=== UNIDADES ===");
        foreach (var kvp in unidadesStats)
        {
            Debug.Log($"{kvp.Key}: Movidas {kvp.Value.cantidadMovida}, Eliminadas {kvp.Value.cantidadEliminada}");
        }
    }

    #endregion
}
