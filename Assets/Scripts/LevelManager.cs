using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Llista de Nivells")]
    public TextAsset[] levels; // Posar lvl.txt
    public int currentLevelIndex = 0;

    [Header("Referències")]
    public MapCreation mapCreator;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        // Comprovar cheats de nivells a cada frame
        CheckLevelCheats();
    }

    // Sistema de Saltar Nivell (Tecles 1-9: Nivells 1 a 9 // Tecla 0: Nivell 10)
    void CheckLevelCheats()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame) LoadLevelCheat(0, 1);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) LoadLevelCheat(1, 2);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) LoadLevelCheat(2, 3);
        if (Keyboard.current.digit4Key.wasPressedThisFrame) LoadLevelCheat(3, 4);
        if (Keyboard.current.digit5Key.wasPressedThisFrame) LoadLevelCheat(4, 5);
        if (Keyboard.current.digit6Key.wasPressedThisFrame) LoadLevelCheat(5, 6);
        if (Keyboard.current.digit7Key.wasPressedThisFrame) LoadLevelCheat(6, 7);
        if (Keyboard.current.digit8Key.wasPressedThisFrame) LoadLevelCheat(7, 8);
        if (Keyboard.current.digit9Key.wasPressedThisFrame) LoadLevelCheat(8, 9);
        if (Keyboard.current.digit0Key.wasPressedThisFrame) LoadLevelCheat(9, 10);
    }

    // Carregar nivell cheat
    void LoadLevelCheat(int levelIndex, int levelNumber)
    {
        if (levelIndex < levels.Length && levels[levelIndex] != null)
        {
            Debug.Log($"Manual: Carregant el nivell: {levelNumber}");
            
            // Mode joc activat
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowGameHUD();
            }
            
            // Treure pausa
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResumeGame();
            }
            
            StopAllCoroutines();
            LoadLevel(levelIndex, false);
        }
        else
        {
            Debug.LogWarning($"No esta el nivell {levelNumber} assignat al LevelManager!");
        }
    }


    // Carregar Nivell
    public void LoadLevel(int index, bool isRestart = false)
    {
        if (index < levels.Length)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopUniqueSound();
                AudioManager.Instance.PlayBackgroundMusic();
            }

            currentLevelIndex = index;
            
            // Actualitzar GameManager amb el nivell actual
            if (GameManager.Instance != null)
            {
                GameManager.Instance.currentLevelIndex = currentLevelIndex;
                
                if (!isRestart)
                {
                    GameManager.Instance.SetLevelStartCheckpoint();
                }
            }
            
            string nomNivell = "NIVELL " + (index + 1);
            Debug.Log($"Carregant {nomNivell} (Restart: {isRestart})");

            // Ensenyar el numero de nivell si no estem reiniciant
            if (!isRestart && UIManager.Instance != null)
            {
                UIManager.Instance.ShowLevelName(nomNivell);
            }

            // Construir següent nivell
            mapCreator.GenerateLevel(levels[index], isRestart);
        }
        else
        {
            Debug.LogWarning("No existeix el nivell (índex: " + index + ")");
        }
    }

    // Guanyar
    public void LevelComplete()
    {
        StartCoroutine(LevelCompleteRoutine());
    }

    IEnumerator LevelCompleteRoutine()
    {
        Debug.Log("Nivell Superat! Iniciant animació...");
        
        // Animacio de victoria (Tiles pugen)
        if (mapCreator != null) mapCreator.AnimateLevelWin();

        // Esperar
        yield return new WaitForSeconds(1.5f);

        // Calcular ultim nivell
        bool isLastLevel = (currentLevelIndex >= levels.Length - 1);

        if (isLastLevel)
        {
            // Acabar el joc
            Debug.Log("Joc Completat, missatge victoria i cap a credits");
            
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowLevelName("JOC COMPLETAT!");
            }
            
            yield return new WaitForSeconds(2.0f);
            
            // Restaurar passos al checkpoint i guardar progres al nivell 10
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestoreToCheckpoint();
                GameManager.Instance.currentLevelIndex = currentLevelIndex;
                GameManager.Instance.SaveGame();
            }
            
            // Anar a la pagina de credits
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowCredits();
            }
        }
        else
        {
            currentLevelIndex++;

            // Guardar
            if (GameManager.Instance != null)
            {
                GameManager.Instance.currentLevelIndex = currentLevelIndex;
                GameManager.Instance.SaveGame();
            }

            // Carregar següent nivell
            LoadLevel(currentLevelIndex, false);
        }
    }

    // Perdre
    public void GameOver()
    {
        StartCoroutine(GameOverRoutine());
    }

    IEnumerator GameOverRoutine()
    {
        Debug.Log("Mort! Iniciant animació...");

        // Animacio de derrota (Tiles cauen)
        if (mapCreator != null) mapCreator.AnimateLevelLose();

        yield return new WaitForSeconds(2.0f);

        // Restaurar checkpoint
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestoreToCheckpoint();
        }

        // Reiniciar Nivell
        LoadLevel(currentLevelIndex, true);
    }
}