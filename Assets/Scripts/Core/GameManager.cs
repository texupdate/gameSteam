using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gerenciador principal do jogo
/// Responsável pelo ciclo de vida geral e transições de cena
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Constants.WorldType CurrentWorld { get; private set; } = Constants.WorldType.Medieval;
    public bool IsInCombat { get; private set; } = false;
    public bool IsPaused { get; private set; } = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Configurar qualidade e FPS
        Application.targetFrameRate = Constants.FPS;
        QualitySettings.vSyncCount = 0;
    }

    private void Start()
    {
        Debug.Log("GameManager iniciado - Soul Dust");
    }

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;
        Debug.Log(IsPaused ? "Jogo pausado" : "Jogo retomado");
    }

    public void StartCombat()
    {
        IsInCombat = true;
        Debug.Log("Combate iniciado");
    }

    public void EndCombat()
    {
        IsInCombat = false;
        Debug.Log("Combate terminado");
    }

    public void ChangeWorld(Constants.WorldType newWorld)
    {
        CurrentWorld = newWorld;
        EventManager.Instance?.TriggerWorldChanged(newWorld);
        Debug.Log($"Mundo alterado para: {newWorld}");
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}