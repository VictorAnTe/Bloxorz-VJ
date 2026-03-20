using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    // Tots els panells
    [Header("Panells Principals")]
    public GameObject mainMenuPanel;    // Panell del menu principal
    public GameObject gameHUDPanel;     // HUD del joc (comptador, boto menu)
    public GameObject pauseMenuPanel;   // Panell de pausa in-game
    public GameObject creditsPanel;     // Panell de credits

    [Header("Panell de Títol de Nivell")]
    public GameObject levelScreenPanel; // El panell negre
    public TextMeshProUGUI levelText;   // El text del nivell

    // Botons Menu Principal
    [Header("Botons del Menú Principal")]
    public Button newGameButton;
    public Button continueButton;
    public Button creditsButton;
    public Button quitButton;

    // Elements in game (boto pausa + contador)
    [Header("HUD In-Game")]
    public TextMeshProUGUI stepsText;   // Comptador de passos
    public Button menuButton;           // Botó "MENU" (top-left)

    // Botons menu de pausa
    [Header("Botons del Menú de Pausa")]
    public Button resumeButton;
    public Button backToMainMenuButton;

    // Configuracions (Temps de nivell)
    [Header("Configuració")]
    public float showDuration = 2.0f;   // Temps que es veu el missatge de nivell
    public bool firstTimeMenu = true;   // Si es la primera vegada que s'obre el menu

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Inicialitzar contador amb el valor del GameMaanager
        if (GameManager.Instance != null)
        {
            UpdateStepsCounter(GameManager.Instance.totalSteps);
        }
        else
        {
            UpdateStepsCounter(0);
        }

        // Configurar listeners dels botons
        SetupButtonListeners();

        // Iniciar al menu principal
        ShowMainMenu();
    }

    // Config Botons
    void SetupButtonListeners()
    {
        // Menú Principal
        if (newGameButton) newGameButton.onClick.AddListener(OnNewGameClicked);
        if (continueButton) continueButton.onClick.AddListener(OnContinueClicked);
        if (creditsButton) creditsButton.onClick.AddListener(OnCreditsClicked);
        if (quitButton) quitButton.onClick.AddListener(OnQuitClicked);

        // HUD In-Game
        if (menuButton) menuButton.onClick.AddListener(OnMenuButtonClicked);

        // Menú de Pausa
        if (resumeButton) resumeButton.onClick.AddListener(OnResumeClicked);
        if (backToMainMenuButton) backToMainMenuButton.onClick.AddListener(OnBackToMainMenuClicked);
    }


    // NAVEGACIO PANELLS

    // Sol Menu Principal
    public void ShowMainMenu()
    {
        SetActivePanel(mainMenuPanel);

        // Actualitzar estat del botó "Continuar" (nomes si tenim alguna cosa guardada)
        if (continueButton != null)
        {
            bool hasSave = GameManager.Instance != null && GameManager.Instance.HasSavedGame();
            continueButton.interactable = hasSave;
            
            var colors = continueButton.colors;
            colors.normalColor = hasSave ? Color.white : new Color(0.5f, 0.5f, 0.5f, 0.5f);
            continueButton.colors = colors;
        }

        // Conficio joc pausat
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
        }
    }

    // Mostrar HUD del joc
    public void ShowGameHUD()
    {
        SetActivePanel(gameHUDPanel);
    }

    // Mostrar HUD + Menu Pausa
    public void ShowPauseMenu()
    {
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }

        // Pausar el joc
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
        }
    }

    // Fora menu pausa
    public void HidePauseMenu()
    {
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }
    }

    // Mostrar Credits
    public void ShowCredits()
    {
        SetActivePanel(creditsPanel);
    }

    // Activar Panell X
    void SetActivePanel(GameObject activePanel)
    {
        if (!firstTimeMenu)
        {
            AudioManager.Instance.PlayMenuOptionSound(Vector3.zero);
        }
        if (mainMenuPanel)
        {
            mainMenuPanel.SetActive(mainMenuPanel == activePanel);
            AudioManager.Instance.PlayMenuMusic();
        }
        else
        {
            AudioManager.Instance.StopMenuMusic();
        }

        if (gameHUDPanel) gameHUDPanel.SetActive(gameHUDPanel == activePanel);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false); // Sempre desactivat per defecte
        if (creditsPanel) creditsPanel.SetActive(creditsPanel == activePanel);
        firstTimeMenu = false;
    }


    // BOTONS

    // Nova Partida
    void OnNewGameClicked()
    {
        Debug.Log("NOVA PARTIDA");

        // Esborrar guardat i reiniciar
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartNewGame();
        }

        // Carregar primer nivell
        if (LevelManager.Instance != null)
        {
            ShowGameHUD();
            LevelManager.Instance.LoadLevel(0, false);
        }
    }
    // Seguir amb partida guardada
    void OnContinueClicked()
    {
        Debug.Log("CONTINUAR PARTIDA");

        if (GameManager.Instance != null && GameManager.Instance.LoadGame())
        {
            ShowGameHUD();

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.LoadLevel(GameManager.Instance.currentLevelIndex, true);
            }
        }
        else
        {
            Debug.LogWarning("No es pot continuar: No hi ha cap partida guardada.");
        }
    }

    // Anar a credits
    void OnCreditsClicked()
    {
        Debug.Log("CRÈDITS");
        ShowCredits();
    }

    // Adeu Joc i guardar
    void OnQuitClicked()
    {
        Debug.Log("SORTIR DEL JOC");

        // Guardar automaticament abans de sortir
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveGame();
        }

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    void OnMenuButtonClicked()
    {
        Debug.Log("Obrint Menú de Pausa");
        ShowPauseMenu();
    }

    void OnResumeClicked()
    {
        Debug.Log("Reprendre Joc");
        HidePauseMenu();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
        }
    }

    void OnBackToMainMenuClicked()
    {
        Debug.Log("Tornant al Menú Principal");

        // Restaurar passos al checkpoint del nivell abans de guardar
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestoreToCheckpoint();
            GameManager.Instance.SaveGame();
        }

        HidePauseMenu();
        ShowMainMenu();

        // Netejar el nivell actual (destruir mapa, jugador, etc.)
        if (LevelManager.Instance != null && LevelManager.Instance.mapCreator != null)
        {
            LevelManager.Instance.mapCreator.ClearLevel();
        }
    }

    // Actualitzar contadors
    public void UpdateStepsCounter(int steps)
    {
        if (stepsText != null)
        {
            stepsText.text = "PASSOS: " + steps;
        }
    }

    public void ShowLevelName(string name)
    {
        // Parar animacions
        StopAllCoroutines();
        StartCoroutine(ShowScreenRoutine(name));
    }

    IEnumerator ShowScreenRoutine(string name)
    {
        if (levelText != null) levelText.text = name;
        if (levelScreenPanel != null) levelScreenPanel.SetActive(true);

        yield return new WaitForSecondsRealtime(showDuration);

        if (levelScreenPanel != null) levelScreenPanel.SetActive(false);
    }
}