using UnityEngine;
using UnityEngine.Events;

public class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager Instance { get; private set; }

    [Header("Player Stats")]
    public int playerLevel = 1;
    public int experience = 0;
    public int currentTier = 1;
    public int maxMana = 50;

    [Header("Experience Requirements")]
    public int[] experienceForLevel = new int[]
    {
        0,      // Level 1
        100,    // Level 2
        250,    // Level 3
        450,    // Level 4
        700,    // Level 5
        1000,   // Level 6
        1350,   // Level 7
        1750,   // Level 8
        2200,   // Level 9
        2700,   // Level 10
        3250,   // Level 11 (Tier 2)
        3850,   // Level 12
        4500,   // Level 13
        5200,   // Level 14
        5950,   // Level 15
        6750,   // Level 16
        7600,   // Level 17
        8500,   // Level 18
        9450,   // Level 19
        10450,  // Level 20
        11500,  // Level 21 (Tier 3)
        12600,  // Level 22
        13750,  // Level 23
        14950,  // Level 24
        16200,  // Level 25
        17500,  // Level 26
        18850,  // Level 27
        20250,  // Level 28
        21700,  // Level 29
        23200,  // Level 30
        24750,  // Level 31 (Tier 4)
        26350,  // Level 32
        28000,  // Level 33
        29700,  // Level 34
        31450,  // Level 35
        33250,  // Level 36
        35100,  // Level 37
        37000,  // Level 38
        38950,  // Level 39
        40950,  // Level 40
        43000,  // Level 41 (Tier 5)
        45100,  // Level 42
        47250,  // Level 43
        49450,  // Level 44
        51700,  // Level 45
        54000,  // Level 46
        56350,  // Level 47
        58750,  // Level 48
        61200,  // Level 49
        63700   // Level 50 (Max)
    };

    [Header("Tier Unlocks")]
    public int[] tierUnlockLevels = new int[] { 1, 11, 21, 31, 41 };

    public UnityEvent<int> onLevelUp;
    public UnityEvent<int> onTierUnlock;

    private void Awake()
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

    private void Start()
    {
        UpdateTier();
    }

    /// <summary>
    /// Adiciona experiência ao jogador
    /// </summary>
    public void AddExperience(int amount)
    {
        experience += amount;
        CheckLevelUp();
    }

    /// <summary>
    /// Verifica se o jogador deve subir de nível
    /// </summary>
    private void CheckLevelUp()
    {
        int newLevel = CalculateLevelFromExperience();

        if (newLevel > playerLevel)
        {
            int levelsGained = newLevel - playerLevel;
            playerLevel = newLevel;

            // Aumenta mana máxima
            maxMana += levelsGained * 10;

            onLevelUp?.Invoke(playerLevel);
            UpdateTier();

            Debug.Log($"Level up! Now level {playerLevel}, Tier {currentTier}");
        }
    }

    /// <summary>
    /// Calcula o nível baseado na experiência
    /// </summary>
    private int CalculateLevelFromExperience()
    {
        for (int i = experienceForLevel.Length - 1; i >= 0; i--)
        {
            if (experience >= experienceForLevel[i])
            {
                return i + 1;
            }
        }
        return 1;
    }

    /// <summary>
    /// Atualiza o tier atual do jogador
    /// </summary>
    private void UpdateTier()
    {
        int newTier = 1;

        for (int i = tierUnlockLevels.Length - 1; i >= 0; i--)
        {
            if (playerLevel >= tierUnlockLevels[i])
            {
                newTier = i + 1;
                break;
            }
        }

        if (newTier > currentTier)
        {
            currentTier = newTier;
            onTierUnlock?.Invoke(currentTier);
            Debug.Log($"Tier unlocked! Now Tier {currentTier}");
        }
    }

    /// <summary>
    /// Retorna a experiência necessária para o próximo nível
    /// </summary>
    public int GetExperienceForNextLevel()
    {
        if (playerLevel >= experienceForLevel.Length)
            return experienceForLevel[experienceForLevel.Length - 1];

        return experienceForLevel[playerLevel];
    }

    /// <summary>
    /// Retorna a experiência necessária para o nível atual
    /// </summary>
    public int GetExperienceForCurrentLevel()
    {
        if (playerLevel <= 1)
            return 0;

        return experienceForLevel[playerLevel - 1];
    }

    /// <summary>
    /// Calcula o progresso para o próximo nível (0-1)
    /// </summary>
    public float GetLevelProgress()
    {
        int currentLevelExp = GetExperienceForCurrentLevel();
        int nextLevelExp = GetExperienceForNextLevel();

        if (nextLevelExp == currentLevelExp)
            return 1f;

        return (float)(experience - currentLevelExp) / (nextLevelExp - currentLevelExp);
    }

    /// <summary>
    /// Verifica se um tier específico está desbloqueado
    /// </summary>
    public bool IsTierUnlocked(int tier)
    {
        return currentTier >= tier;
    }

    /// <summary>
    /// Salva os dados de progressão
    /// </summary>
    public void SaveProgression()
    {
        PlayerPrefs.SetInt("PlayerLevel", playerLevel);
        PlayerPrefs.SetInt("Experience", experience);
        PlayerPrefs.SetInt("CurrentTier", currentTier);
        PlayerPrefs.SetInt("MaxMana", maxMana);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Carrega os dados de progressão
    /// </summary>
    public void LoadProgression()
    {
        playerLevel = PlayerPrefs.GetInt("PlayerLevel", 1);
        experience = PlayerPrefs.GetInt("Experience", 0);
        currentTier = PlayerPrefs.GetInt("CurrentTier", 1);
        maxMana = PlayerPrefs.GetInt("MaxMana", 50);
    }
}