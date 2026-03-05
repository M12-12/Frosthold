using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;


public class HistorialUI : MonoBehaviour
{
    public GameObject historialPanel;
    public Transform partidasContainer; 
    public GameObject partidaRowPrefab; 
    public Button cerrarButton;
    
    [Header("Feedback")]
    public TextMeshProUGUI mensajeCarga;

    [Header("Estadísticas Generales")]
    public TextMeshProUGUI totalPartidasText;
    public TextMeshProUGUI totalEnemigosText;
    public TextMeshProUGUI promedioTurnosText;

    private List<PartidaHistorial> partidasActuales = new List<PartidaHistorial>();

    void Start()
    {
        CargarHistorial();

        if (cerrarButton != null)
            cerrarButton.onClick.AddListener(CerrarHistorial);
        
    }

    
    public void MostrarHistorial()
    {
        if (!FrostholdAPIManager.Instance.isLoggedIn)
        {
            Debug.LogWarning("[Historial] Usuario no ha iniciado sesión");
            return;
        }

        historialPanel.SetActive(true);
        CargarHistorial();
    }

   
    public void CargarHistorial()
    {
        if (mensajeCarga != null)
            mensajeCarga.text = "Cargando historial...";


        StartCoroutine(FrostholdAPIManager.Instance.GetUserHistory(OnHistorialCargado));
    }

    void OnHistorialCargado(bool success, string jsonResponse)
    {
        if (!success)
        {
            if (mensajeCarga != null)
                mensajeCarga.text = "Error al cargar historial";
            Debug.LogError($"[Historial] Error: {jsonResponse}");
            return;
        }

        try
        {
            
            HistorialResponse response = JsonUtility.FromJson<HistorialResponse>(jsonResponse);
            
            if (response == null || response.partidas == null)
            {
                if (mensajeCarga != null)
                    mensajeCarga.text = "No hay partidas registradas";
                return;
            }

            partidasActuales = response.partidas;
            
            ActualizarEstadisticasGenerales(response);

            LimpiarLista();

            foreach (var partida in response.partidas)
            {
                CrearFilaPartida(partida);
            }

            if (mensajeCarga != null)
                mensajeCarga.text = $"{response.totalPartidas} partidas encontradas";

            Debug.Log($"[Historial] Cargadas {response.totalPartidas} partidas");
        }
        catch (Exception e)
        {
            Debug.LogError($"[Historial] Error al parsear JSON: {e.Message}");
            if (mensajeCarga != null)
                mensajeCarga.text = "Error al procesar datos";
        }
    }

    void ActualizarEstadisticasGenerales(HistorialResponse response)
    {
        if (totalPartidasText != null)
            totalPartidasText.text = $"Total Partidas: {response.totalPartidas}";

        if (response.partidas != null && response.partidas.Count > 0)
        {
            int totalEnemigos = 0;
            int totalTurnos = 0;

            foreach (var partida in response.partidas)
            {
                totalEnemigos += partida.enemigos;
                totalTurnos += partida.turnos;
            }

            if (totalEnemigosText != null)
                totalEnemigosText.text = $"Total Enemigos: {totalEnemigos}";

            if (promedioTurnosText != null)
            {
                float promedio = (float)totalTurnos / response.partidas.Count;
                promedioTurnosText.text = $"Promedio Turnos: {promedio:F1}";
            }
        }
    }

    void LimpiarLista()
    {
        if (partidasContainer == null) return;

        foreach (Transform child in partidasContainer)
        {
            Destroy(child.gameObject);
        }
    }

    void CrearFilaPartida(PartidaHistorial partida)
    {
        if (partidaRowPrefab == null || partidasContainer == null)
        {
            Debug.LogError("[Historial] Prefab o Container no asignado");
            return;
        }

        GameObject row = Instantiate(partidaRowPrefab, partidasContainer);
        PartidaRowUI rowUI = row.GetComponent<PartidaRowUI>();

        if (rowUI != null)
        {
            rowUI.Setup(partida);
        }
        else
        {
            Debug.LogError("[Historial] El prefab no tiene componente PartidaRowUI");
        }
    }

    void CerrarHistorial()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        SceneManager.LoadScene("Logueado");
    }
}

#region Clases de Datos

[Serializable]
public class HistorialResponse
{
    public bool success;
    public string usuario;
    public int totalPartidas;
    public List<PartidaHistorial> partidas;
}

[Serializable]
public class PartidaHistorial
{
    public int id;
    public int idUsuario;
    public int turnos;
    public int enemigos;
    public int movimientos;
    public string fecha;

    public DateTime GetFechaDateTime()
    {
        try
        {
            return DateTime.Parse(fecha);
        }
        catch
        {
            return DateTime.Now;
        }
    }

    public string GetFechaFormateada()
    {
        DateTime dt = GetFechaDateTime();
        return dt.ToString("dd/MM/yyyy");
    }
}

#endregion
