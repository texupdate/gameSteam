using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AncientWorldManager : MonoBehaviour
{
    public static AncientWorldManager Instance { get; private set; }

    [Header("References")]
    public AncientWorldConfig config;
    public CreatureEncounter creatureEncounter;

    [Header("Runtime State")]
    public AncientWorldProgressData progress;

    public UnityEvent<string> onAreaChanged;
    public UnityEvent<string> onRuneUnlocked;
    public UnityEvent onWorldCompleted;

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
        InitializeWorld();
    }

    public void InitializeWorld()
    {
        if (config == null)
        {
            Debug.LogError("[AncientWorldManager] Config não atribuída.");
            return;
        }

        progress = AncientWorldProgressService.Load();

        if (string.IsNullOrWhiteSpace(progress.currentAreaId))
            progress.currentAreaId = config.startAreaId;

        if (!progress.visitedAreas.Contains(progress.currentAreaId))
            progress.visitedAreas.Add(progress.currentAreaId);

        ApplyAreaToEncounter(progress.currentAreaId);
        AncientWorldProgressService.Save(progress);
    }

    public bool TravelToArea(string areaId)
    {
        if (!IsAreaUnlocked(areaId))
            return false;

        progress.currentAreaId = areaId;

        if (!progress.visitedAreas.Contains(areaId))
            progress.visitedAreas.Add(areaId);

        ApplyAreaToEncounter(areaId);
        AncientWorldProgressService.Save(progress);
        onAreaChanged?.Invoke(areaId);
        return true;
    }

    public bool IsAreaUnlocked(string areaId)
    {
        if (config == null)
            return false;

        AncientWorldArea area = config.GetArea(areaId);
        if (area == null)
            return false;

        int playerTier = ProgressionManager.Instance != null ? ProgressionManager.Instance.currentTier : 1;
        if (playerTier < area.minTier)
            return false;

        int unlockedRunes = progress != null && progress.unlockedRunes != null ? progress.unlockedRunes.Count : 0;
        if (unlockedRunes < area.requiredRunes)
            return false;

        return true;
    }

    public bool UnlockRuneInCurrentArea()
    {
        if (config == null || progress == null)
            return false;

        AncientWorldArea area = config.GetArea(progress.currentAreaId);
        if (area == null || !area.isSacredPlace || string.IsNullOrWhiteSpace(area.runeId))
            return false;

        if (progress.unlockedRunes.Contains(area.runeId))
            return false;

        progress.unlockedRunes.Add(area.runeId);

        if (ProgressionManager.Instance != null)
            ProgressionManager.Instance.AddExperience(250);

        AncientWorldProgressService.Save(progress);
        onRuneUnlocked?.Invoke(area.runeId);

        if (progress.unlockedRunes.Count >= 3 && !progress.worldCompleted)
        {
            progress.worldCompleted = true;
            AncientWorldProgressService.Save(progress);
            onWorldCompleted?.Invoke();
        }

        return true;
    }

    public List<AncientWorldArea> GetAccessibleAreas()
    {
        List<AncientWorldArea> result = new List<AncientWorldArea>();

        if (config == null)
            return result;

        foreach (var area in config.areas)
        {
            if (area != null && IsAreaUnlocked(area.areaId))
                result.Add(area);
        }

        return result;
    }

    public string GetCurrentAreaDisplayName()
    {
        if (config == null || progress == null)
            return string.Empty;

        AncientWorldArea area = config.GetArea(progress.currentAreaId);
        return area != null ? area.displayName : string.Empty;
    }

    private void ApplyAreaToEncounter(string areaId)
    {
        AncientWorldArea area = config.GetArea(areaId);
        if (area == null)
            return;

        if (creatureEncounter == null)
            creatureEncounter = FindObjectOfType<CreatureEncounter>();

        if (creatureEncounter != null)
        {
            creatureEncounter.SetCurrentArea(area.displayName, config.worldType);
            creatureEncounter.baseEncounterChance = 0.05f * area.encounterModifier;
        }
    }
}
