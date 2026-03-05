using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


public class LoginUI : MonoBehaviour
{
    public GameObject loginPanel;
    public GameObject registerPanel;

    public TMP_InputField loginUsernameInput;
    public TMP_InputField loginPasswordInput;
    public Button loginButton;
    public Button goToRegisterButton;

    public TMP_InputField registerUsernameInput;
    public TMP_InputField registerPasswordInput;
    public TMP_InputField registerConfirmPasswordInput;
    public Button registerButton;
    public Button goToLoginButton;

    public TextMeshProUGUI feedbackText;
    public Color successColor = Color.green;
    public Color errorColor = Color.red;

    public string gameSceneName = "Logueado";

    public bool skipLoginInEditor = false;

    private bool isProcessing = false;

    void Start()
    {
        SetupButtons();
        ShowLoginPanel();
        ClearFeedback();

        if (skipLoginInEditor && Application.isEditor)
        {
            Debug.Log("[Login] Saltando login en editor - Modo debug");
            LoadGameScene();
        }
    }

    void SetupButtons()
    {
        loginButton.onClick.AddListener(OnLoginButtonClicked);
        registerButton.onClick.AddListener(OnRegisterButtonClicked);
        goToRegisterButton.onClick.AddListener(ShowRegisterPanel);
        goToLoginButton.onClick.AddListener(ShowLoginPanel);
    }

    #region Navegación entre paneles

    public void ShowLoginPanel()
    {
        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
        ClearFeedback();
        ClearInputs();
    }

    public void ShowRegisterPanel()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        loginPanel.SetActive(false);
        registerPanel.SetActive(true);
        ClearFeedback();
        ClearInputs();
    }

    public void TitleScreen()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        SceneManager.LoadScene("MainMenu");
    }

    #endregion

    #region Login

    void OnLoginButtonClicked()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        if (isProcessing) return;

        string username = loginUsernameInput.text.Trim();
        string password = loginPasswordInput.text;

        if (string.IsNullOrEmpty(username))
        {
            ShowFeedback("Por favor ingresa tu usuario", false);
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            ShowFeedback("Por favor ingresa tu contraseña", false);
            return;
        }

        isProcessing = true;
        loginButton.interactable = false;
        ShowFeedback("Conectando...", true);

        StartCoroutine(FrostholdAPIManager.Instance.Login(username, password, OnLoginResponse));
    }

    void OnLoginResponse(bool success, string message)
    {
        isProcessing = false;
        loginButton.interactable = true;

        if (success)
        {
            ShowFeedback($"¡Bienvenido, {FrostholdAPIManager.Instance.currentUser}!", true);
            Debug.Log($"[Login] Login exitoso - Cargando escena del juego");
            
            Invoke(nameof(LoadGameScene), 1f);
        }
        else
        {
            ShowFeedback(message, false);
        }
    }

    #endregion

    #region Registro

    void OnRegisterButtonClicked()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        if (isProcessing) return;

        string username = registerUsernameInput.text.Trim();
        string password = registerPasswordInput.text;
        string confirmPassword = registerConfirmPasswordInput.text;

        if (string.IsNullOrEmpty(username))
        {
            ShowFeedback("Por favor ingresa un nombre de usuario", false);
            return;
        }

        if (username.Length < 3)
        {
            ShowFeedback("El usuario debe tener al menos 3 caracteres", false);
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            ShowFeedback("Por favor ingresa una contraseña", false);
            return;
        }

        if (password.Length < 6)
        {
            ShowFeedback("La contraseña debe tener al menos 6 caracteres", false);
            return;
        }

        if (password != confirmPassword)
        {
            ShowFeedback("Las contraseñas no coinciden", false);
            return;
        }

        isProcessing = true;
        registerButton.interactable = false;
        ShowFeedback("Creando cuenta...", true);

        StartCoroutine(FrostholdAPIManager.Instance.RegisterUser(username, password, OnRegisterResponse));
    }

    void OnRegisterResponse(bool success, string message)
    {
        isProcessing = false;
        registerButton.interactable = true;

        if (success)
        {
            ShowFeedback("¡Cuenta creada! Ahora puedes iniciar sesión", true);
            
            Invoke(nameof(ShowLoginPanel), 2f);
        }
        else
        {
            ShowFeedback(message, false);
        }
    }

    #endregion

    #region Utilidades

    void ShowFeedback(string message, bool isSuccess)
    {
        feedbackText.text = message;
        feedbackText.color = isSuccess ? successColor : errorColor;
        feedbackText.gameObject.SetActive(true);
    }

    void ClearFeedback()
    {
        feedbackText.text = "";
        feedbackText.gameObject.SetActive(false);
    }

    void ClearInputs()
    {
        loginUsernameInput.text = "";
        loginPasswordInput.text = "";
        registerUsernameInput.text = "";
        registerPasswordInput.text = "";
        registerConfirmPasswordInput.text = "";
    }

    void LoadGameScene()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    #endregion
}
