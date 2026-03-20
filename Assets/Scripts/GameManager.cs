using UnityEngine;


// GameManager: Gestiona dades globals del joc (passos, pausa i guardar/carregar)
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Estadístiques Globals")]
    public int levelStartSteps = 0; // Passos al iniciar el nivell, per fer els resets
    public int totalSteps = 0;      // Comptador passos
    public int currentLevelIndex = 0; // Nivell actual

    [Header("Estat del Joc")]
    public bool isPaused = false;    // Pausa

    // Claus
    private const string KEY_SAVED_LEVEL = "SavedLevel";
    private const string KEY_SAVED_STEPS = "SavedSteps";
    private const string KEY_HAS_SAVE = "HasSave";

    void Awake()
    {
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

    // Incrementa el comptador de passos en 1 i actualitza la UI.
    public void AddStep()
    {
        totalSteps++;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateStepsCounter(totalSteps);
        }
    }

    // Establir passos al inici
    public void SetLevelStartCheckpoint()
    {
        levelStartSteps = totalSteps;
        Debug.Log($"Passos inici nivell: {levelStartSteps}");
    }

    // Restaurar a passos inici
    public void RestoreToCheckpoint()
    {
        totalSteps = levelStartSteps;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateStepsCounter(totalSteps);
        }
        
        Debug.Log($"Passos resetejats a: {totalSteps}");
    }

    // Guardat a PlayerPrefs quan es dona exit del joc
    public void SaveGame()
    {
        PlayerPrefs.SetInt(KEY_SAVED_LEVEL, currentLevelIndex);
        PlayerPrefs.SetInt(KEY_SAVED_STEPS, totalSteps);
        PlayerPrefs.SetInt(KEY_HAS_SAVE, 1); // Marca que existeix un guardat
        PlayerPrefs.Save();

        Debug.Log($"Partida guardada: Nivell {currentLevelIndex + 1}, Passos {totalSteps}");
    }

    // Carrega el progres guardat des de PlayerPrefs.
    public bool LoadGame()
    {
        if (!HasSavedGame())
        {
            Debug.LogWarning("No hi ha cap partida guardada");
            return false;
        }

        currentLevelIndex = PlayerPrefs.GetInt(KEY_SAVED_LEVEL, 0);
        totalSteps = PlayerPrefs.GetInt(KEY_SAVED_STEPS, 0);
        levelStartSteps = totalSteps; // El valor inicial es el guardat

        Debug.Log($"Partida carregada: Nivell {currentLevelIndex + 1}, Passos {totalSteps}");
        
        // Actualitzar UI
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateStepsCounter(totalSteps);
        }

        return true;
    }

    // Existeix partida?
    public bool HasSavedGame()
    {
        return PlayerPrefs.GetInt(KEY_HAS_SAVE, 0) == 1;
    }

    // Borrar les dades quan es fa la nova partida
    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey(KEY_SAVED_LEVEL);
        PlayerPrefs.DeleteKey(KEY_SAVED_STEPS);
        PlayerPrefs.DeleteKey(KEY_HAS_SAVE);
        PlayerPrefs.Save();

        Debug.Log("Dades esborrades");
    }

    // Crear nova partida
    public void StartNewGame()
    {
        DeleteSave();
        totalSteps = 0;
        levelStartSteps = 0;
        currentLevelIndex = 0;
        isPaused = false;

        Debug.Log("Nova partida");
    }

    // Pausa
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        Debug.Log("Joc pausat");
    }

    // Resume joc
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        Debug.Log("Tornar al Joc");
    }
}
