using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Interface de usuário principal do jogo
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI manaText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider manaSlider;

    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Canvas combatCanvas;
    [SerializeField] private Canvas inventoryCanvas;
    [SerializeField] private Canvas pauseMenuCanvas;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Inscrever-se em eventos
        if (EventManager.Instance != null)
        {
            EventManager.Instance.OnCombatStarted += OnCombatStarted;
            EventManager.Instance.OnCombatEnded += OnCombatEnded;
        }
    }

    public void UpdateHealthUI(int current, int max)
    {
        if (healthText != null)
            healthText.text = $"HP: {current}/{max}";

        if (healthSlider != null)
            healthSlider.value = (float)current / max;
    }

    public void UpdateManaUI(int current, int max)
    {
        if (manaText != null)
            manaText.text = $"Mana: {current}/{max}";

        if (manaSlider != null)
            manaSlider.value = (float)current / max;
    }

    public void UpdateLevelUI(int level)
    {
        if (levelText != null)
            levelText.text = $"Level: {level}";
    }

    public void ShowInventory()
    {
        if (inventoryCanvas != null)
            inventoryCanvas.gameObject.SetActive(true);
    }

    public void HideInventory()
    {
        if (inventoryCanvas != null)
            inventoryCanvas.gameObject.SetActive(false);
    }

    public void ShowPauseMenu()
    {
        if (pauseMenuCanvas != null)
            pauseMenuCanvas.gameObject.SetActive(true);
    }

    public void HidePauseMenu()
    {
        if (pauseMenuCanvas != null)
            pauseMenuCanvas.gameObject.SetActive(false);
    }

    private void OnCombatStarted(CombatUnit attacker, CombatUnit defender)
    {
        if (combatCanvas != null)
            combatCanvas.gameObject.SetActive(true);
    }

    private void OnCombatEnded(CombatUnit attacker, CombatUnit defender)
    {
        if (combatCanvas != null)
            combatCanvas.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (EventManager.Instance != null)
        {
            EventManager.Instance.OnCombatStarted -= OnCombatStarted;
            EventManager.Instance.OnCombatEnded -= OnCombatEnded;
        }
    }
}