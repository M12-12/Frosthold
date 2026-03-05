using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;

public class LeaderboardUI : MonoBehaviour
{
    public GameObject leaderboardPanel;
    public Button cerrarButton;

    public GameObject miPosicionPanel;
    public TextMeshProUGUI miPosicionText;
    public TextMeshProUGUI miRecordText;

    public Transform rankingContainer;
    public GameObject rankingRowPrefab;

    public TextMeshProUGUI mensajeText;

    void Start()
    {
        MostrarLeaderboard();
        if (cerrarButton != null)
            cerrarButton.onClick.AddListener(CerrarPanel);
    }

    public void MostrarLeaderboard()
    {
        if (!FrostholdAPIManager.Instance.isLoggedIn)
        {
            Debug.LogWarning("[Leaderboard] Usuario no ha iniciado sesión");
            return;
        }

        leaderboardPanel.SetActive(true);
        CargarMiPosicion();
        CargarLeaderboard();
        
    }

    public void CargarLeaderboard()
    {
        if (mensajeText != null)
            mensajeText.text = "Cargando ranking...";

        StartCoroutine(FrostholdAPIManager.Instance.GetLeaderboard(10, OnLeaderboardCargado));
    }

    void OnLeaderboardCargado(bool success, string jsonResponse)
    {
        if (!success)
        {
            if (mensajeText != null)
                mensajeText.text = "Error al cargar ranking";
            return;
        }

        try
        {
            LeaderboardResponse response = JsonUtility.FromJson<LeaderboardResponse>(jsonResponse);

            if (response == null || response.leaderboard == null)
            {
                if (mensajeText != null)
                    mensajeText.text = "No hay datos";
                return;
            }

            LimpiarTabla();
            MostrarRanking(response.leaderboard);

            if (mensajeText != null)
                mensajeText.text = $"Top {response.totalRegistros}";
        }
        catch (Exception e)
        {
            Debug.LogError($"[Leaderboard] Error: {e.Message}");
        }
    }

    void MostrarRanking(List<RecordLeaderboard> records)
    {
        foreach (var record in records)
        {
            GameObject row = Instantiate(rankingRowPrefab, rankingContainer);
            LeaderboardRowUI rowUI = row.GetComponent<LeaderboardRowUI>();

            if (rowUI != null)
            {
                rowUI.Setup(record);
                if (record.jugador == FrostholdAPIManager.Instance.currentUser)
                    rowUI.HighlightAsCurrentUser();
            }
        }
    }

    void CargarMiPosicion()
    {
        StartCoroutine(FrostholdAPIManager.Instance.GetMyRank(OnMiPosicionCargada));
    }

    void OnMiPosicionCargada(bool success, string jsonResponse)
    {
        Debug.Log("=== CARGANDO MI POSICIÓN ===");
        Debug.Log($"Success: {success}");
        Debug.Log($"JSON recibido: {jsonResponse}");

        if (!success)
        {
            Debug.LogWarning($"[Leaderboard] Error al cargar posición: {jsonResponse}");
            if (miPosicionPanel != null)
                miPosicionPanel.SetActive(false);
            return;
        }

        if (string.IsNullOrEmpty(jsonResponse))
        {
            Debug.LogWarning("[Leaderboard] JSON vacío");
            if (miPosicionPanel != null)
                miPosicionPanel.SetActive(false);
            return;
        }

        try
        {
            Debug.Log("Intentando parsear JSON...");
            MiPosicionResponse response = JsonUtility.FromJson<MiPosicionResponse>(jsonResponse);

            Debug.Log($"Response parseado - success: {response?.success}");
            Debug.Log($"miPosicion es null? {response?.miPosicion == null}");

            if (response != null && response.success && response.miPosicion != null)
            {
                Debug.Log("✓ Datos válidos encontrados");

                if (miPosicionPanel != null)
                {
                    miPosicionPanel.SetActive(true);
                    Debug.Log("✓ Panel activado");
                }

                if (miPosicionText != null)
                {
                    string textoPos = $"Tu Posición: #{response.miPosicion.posicion} de {response.miPosicion.totalJugadores}";
                    miPosicionText.text = textoPos;
                    Debug.Log($"✓ Texto posición: {textoPos}");
                }
                else
                {
                    Debug.LogError("✗ miPosicionText es NULL");
                }

                if (miRecordText != null)
                {
                    string textoRecord = $"Tu Récord: {response.miPosicion.mejorPartida} enemigos en {response.miPosicion.turnosMejor} turnos";
                    miRecordText.text = textoRecord;
                    Debug.Log($"✓ Texto récord: {textoRecord}");
                }
                else
                {
                    Debug.LogError("✗ miRecordText es NULL");
                }

                Debug.Log("=== POSICIÓN CARGADA EXITOSAMENTE ===");
            }
            else
            {
                Debug.LogWarning("Datos inválidos o vacíos");
                if (miPosicionPanel != null)
                    miPosicionPanel.SetActive(false);
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[Leaderboard] ERROR al parsear: {e.Message}");
            Debug.LogError($"Stack trace: {e.StackTrace}");
            if (miPosicionPanel != null)
                miPosicionPanel.SetActive(false);
        }
    }

    void LimpiarTabla()
    {
        if (rankingContainer == null) return;
        foreach (Transform child in rankingContainer)
            Destroy(child.gameObject);
    }

    void CerrarPanel()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        SceneManager.LoadScene("Logueado");
    }
}

[Serializable]
public class LeaderboardResponse
{
    public bool success;
    public int totalRegistros;
    public List<RecordLeaderboard> leaderboard;
}

[Serializable]
public class RecordLeaderboard
{
    public int posicion;
    public string jugador;
    public int enemigos;
    public int turnos;
    public int movimientos;
    public float eficiencia;
    public string fecha;
}

[Serializable]
public class MiPosicionResponse
{
    public bool success;
    public MiPosicion miPosicion;
}

[Serializable]
public class MiPosicion
{
    public int posicion;
    public string jugador;
    public int mejorPartida;
    public int turnosMejor;
    public int totalJugadores;
}
