using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System;


public class FrostholdAPIManager : MonoBehaviour
{
    public static FrostholdAPIManager Instance { get; private set; }

    private const string BASE_URL = "http://localhost:8080/api";

    public bool useAPI = true;

    public string currentUser = "";
    public int currentUserId = -1;
    public bool isLoggedIn = false;

    void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #region Clases de Datos (DTOs)

    [Serializable]
    public class LoginRequest
    {
        public string usuario;
        public string contrasena;
    }

    [Serializable]
    public class RegisterRequest
    {
        public string usuario;
        public string contrasena;
    }

    [Serializable]
    public class APIResponse
    {
        public bool success;
        public string message;
        public int userId;
        public string usuario;
        public int partidaId;
    }

    [Serializable]
    public class GameDataRequest
    {
        public string usuario;
        public PartidaData partida;
        public EstadisticasData estadisticas;
        public List<UnidadData> unidades;
    }

    [Serializable]
    public class PartidaData
    {
        public int turnos;
        public int enemigos;
        public int movimientos;
        public string fecha;
    }

    [Serializable]
    public class EstadisticasData
    {
        public int ataques;
        public int defensas;
        public int totalAtaque;
        public int totalDefensa;
    }

    [Serializable]
    public class UnidadData
    {
        public string unidad;
        public int cantidadMovida;
        public int cantidadEliminada;
    }

    #endregion

    #region Autenticación

    public IEnumerator RegisterUser(string usuario, string contrasena, Action<bool, string> callback)
    {
        if (!useAPI)
        {
            callback?.Invoke(true, "Modo offline - Registro simulado");
            yield break;
        }

        RegisterRequest request = new RegisterRequest
        {
            usuario = usuario,
            contrasena = contrasena
        };

        string json = JsonUtility.ToJson(request);
        Debug.Log($"[API] Registrando usuario: {usuario}");

        using (UnityWebRequest webRequest = CreatePostRequest(BASE_URL + "/auth/register", json))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                APIResponse response = JsonUtility.FromJson<APIResponse>(webRequest.downloadHandler.text);
                
                if (response.success)
                {
                    Debug.Log($"[API] Usuario registrado exitosamente: {response.message}");
                    callback?.Invoke(true, response.message);
                }
                else
                {
                    Debug.LogWarning($"[API] Error en registro: {response.message}");
                    callback?.Invoke(false, response.message);
                }
            }
            else
            {
                string error = $"Error de conexión: {webRequest.error}";
                Debug.LogError($"[API] {error}");
                callback?.Invoke(false, error);
            }
        }
    }

    public IEnumerator Login(string usuario, string contrasena, Action<bool, string> callback)
    {
        if (!useAPI)
        {
            currentUser = usuario;
            currentUserId = 1;
            isLoggedIn = true;
            callback?.Invoke(true, "Modo offline - Login simulado");
            yield break;
        }

        LoginRequest request = new LoginRequest
        {
            usuario = usuario,
            contrasena = contrasena
        };

        string json = JsonUtility.ToJson(request);
        Debug.Log($"[API] Intentando login: {usuario}");

        using (UnityWebRequest webRequest = CreatePostRequest(BASE_URL + "/auth/login", json))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                APIResponse response = JsonUtility.FromJson<APIResponse>(webRequest.downloadHandler.text);
                
                if (response.success)
                {
                    currentUser = response.usuario;
                    currentUserId = response.userId;
                    isLoggedIn = true;

                    Debug.Log($"[API] Login exitoso - Usuario: {currentUser}, ID: {currentUserId}");
                    callback?.Invoke(true, response.message);
                }
                else
                {
                    Debug.LogWarning($"[API] Login fallido: {response.message}");
                    callback?.Invoke(false, response.message);
                }
            }
            else
            {
                string error = $"Error de conexión: {webRequest.error}";
                Debug.LogError($"[API] {error}");
                callback?.Invoke(false, error);
            }
        }
    }

    public void Logout()
    {
        currentUser = "";
        currentUserId = -1;
        isLoggedIn = false;
        Debug.Log("[API] Sesión cerrada");
    }

    #endregion

    #region Datos de Partida

    public IEnumerator SaveGameData(
        int turnos, 
        int enemigos, 
        int movimientos,
        int ataques,
        int defensas,
        int totalAtaque,
        int totalDefensa,
        Dictionary<string, UnidadStats> unidadesStats,
        Action<bool, string> callback)
    {
        if (!useAPI || !isLoggedIn)
        {
            Debug.LogWarning("[API] No se pueden guardar datos - API desactivada o no hay sesión");
            callback?.Invoke(false, "No conectado al servidor");
            yield break;
        }

        PartidaData partidaData = new PartidaData
        {
            turnos = turnos,
            enemigos = enemigos,
            movimientos = movimientos,
            fecha = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
        };

        EstadisticasData estadisticasData = new EstadisticasData
        {
            ataques = ataques,
            defensas = defensas,
            totalAtaque = totalAtaque,
            totalDefensa = totalDefensa
        };

        List<UnidadData> unidadesData = new List<UnidadData>();
        foreach (var kvp in unidadesStats)
        {
            unidadesData.Add(new UnidadData
            {
                unidad = kvp.Key,
                cantidadMovida = kvp.Value.cantidadMovida,
                cantidadEliminada = kvp.Value.cantidadEliminada
            });
        }

        GameDataRequest gameData = new GameDataRequest
        {
            usuario = currentUser,
            partida = partidaData,
            estadisticas = estadisticasData,
            unidades = unidadesData
        };

        string json = JsonUtility.ToJson(gameData);
        Debug.Log($"[API] Enviando datos de partida:\n{json}");

        using (UnityWebRequest webRequest = CreatePostRequest(BASE_URL + "/game/save", json))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                APIResponse response = JsonUtility.FromJson<APIResponse>(webRequest.downloadHandler.text);
                
                if (response.success)
                {
                    Debug.Log($"[API] Partida guardada exitosamente - ID: {response.partidaId}");
                    callback?.Invoke(true, $"Partida guardada (ID: {response.partidaId})");
                }
                else
                {
                    Debug.LogWarning($"[API] Error al guardar: {response.message}");
                    callback?.Invoke(false, response.message);
                }
            }
            else
            {
                string error = $"Error de conexión: {webRequest.error}";
                Debug.LogError($"[API] {error}");
                callback?.Invoke(false, error);
            }
        }
    }

    #endregion

    #region Historial y Estadísticas

    public IEnumerator GetUserHistory(Action<bool, string> callback)
    {
        if (!useAPI || !isLoggedIn)
        {
            Debug.LogWarning("[API] No se puede obtener historial - API desactivada o no hay sesión");
            callback?.Invoke(false, "No conectado al servidor");
            yield break;
        }

        string url = $"{BASE_URL}/game/history/{currentUser}";
        Debug.Log($"[API] Obteniendo historial: {url}");

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"[API] Historial obtenido exitosamente");
                callback?.Invoke(true, webRequest.downloadHandler.text);
            }
            else
            {
                string error = $"Error de conexión: {webRequest.error}";
                Debug.LogError($"[API] {error}");
                callback?.Invoke(false, error);
            }
        }
    }

    public IEnumerator GetGameDetails(int partidaId, Action<bool, string> callback)
    {
        if (!useAPI || !isLoggedIn)
        {
            Debug.LogWarning("[API] No se pueden obtener detalles - API desactivada o no hay sesión");
            callback?.Invoke(false, "No conectado al servidor");
            yield break;
        }

        string url = $"{BASE_URL}/game/details/{partidaId}";
        Debug.Log($"[API] Obteniendo detalles de partida: {url}");

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"[API] Detalles obtenidos exitosamente");
                callback?.Invoke(true, webRequest.downloadHandler.text);
            }
            else
            {
                string error = $"Error de conexión: {webRequest.error}";
                Debug.LogError($"[API] {error}");
                callback?.Invoke(false, error);
            }
        }
    }

    public IEnumerator GetUserStats(Action<bool, string> callback)
    {
        if (!useAPI || !isLoggedIn)
        {
            Debug.LogWarning("[API] No se pueden obtener estadísticas - API desactivada o no hay sesión");
            callback?.Invoke(false, "No conectado al servidor");
            yield break;
        }

        string url = $"{BASE_URL}/stats/user/{currentUser}";
        Debug.Log($"[API] Obteniendo estadísticas: {url}");

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"[API] Estadísticas obtenidas exitosamente");
                callback?.Invoke(true, webRequest.downloadHandler.text);
            }
            else
            {
                string error = $"Error de conexión: {webRequest.error}";
                Debug.LogError($"[API] {error}");
                callback?.Invoke(false, error);
            }
        }
    }

    public IEnumerator GetLeaderboard(int limit, Action<bool, string> callback)
    {
        if (!useAPI)
        {
            callback?.Invoke(false, "API desactivada");
            yield break;
        }

        string url = $"{BASE_URL}/game/leaderboard?limit={limit}";
        Debug.Log($"[API] Obteniendo leaderboard: {url}");

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("[API] Leaderboard obtenido");
                callback?.Invoke(true, webRequest.downloadHandler.text);
            }
            else
            {
                callback?.Invoke(false, webRequest.error);
            }
        }
    }

    public IEnumerator GetMyRank(Action<bool, string> callback)
    {
       
        Debug.Log($"useAPI: {useAPI}");
        Debug.Log($"isLoggedIn: {isLoggedIn}");
        Debug.Log($"currentUser: '{currentUser}'");

        if (!useAPI || !isLoggedIn)
        {
            string razon = !useAPI ? "API desactivada" : "No hay sesión";
            Debug.LogError($"✗ GetMyRank CANCELADO - Razón: {razon}");
            callback?.Invoke(false, "No hay sesión");
            yield break;
        }

        string url = $"{BASE_URL}/game/my-rank/{currentUser}";
        Debug.Log($"[API] URL completa: {url}");

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            Debug.Log("[API] → Enviando petición...");
            yield return webRequest.SendWebRequest();

            Debug.Log($"[API] ← Respuesta recibida");
            Debug.Log($"[API] Código HTTP: {webRequest.responseCode}");
            Debug.Log($"[API] Estado: {webRequest.result}");
            Debug.Log($"[API] Error (si hay): {webRequest.error}");

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"[API] ✓ SUCCESS");
                Debug.Log($"[API] JSON completo: {webRequest.downloadHandler.text}");
                callback?.Invoke(true, webRequest.downloadHandler.text);
            }
            else
            {
                Debug.LogError($"[API] ✗ FALLO");
                Debug.LogError($"[API] Error: {webRequest.error}");
                Debug.LogError($"[API] Respuesta: {webRequest.downloadHandler?.text}");
                callback?.Invoke(false, webRequest.error);
            }
        }

    }


    #endregion

    #region Métodos Auxiliares

    private UnityWebRequest CreatePostRequest(string url, string json)
    {
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        
        UnityWebRequest request = new UnityWebRequest(url, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        
        return request;
    }

    #endregion
}

[Serializable]
public class UnidadStats
{
    public int cantidadMovida = 0;
    public int cantidadEliminada = 0;
}
