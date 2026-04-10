using UnityEngine;

public class CreatureEncounter : MonoBehaviour
{
    [Header("Encounter Settings")]
    public WorldType currentWorld;
    public string currentArea;
    public float encounterCheckInterval = 5f; // Check every 5 seconds
    public float baseEncounterChance = 0.05f; // 5% base chance

    private float lastEncounterCheck;
    private bool playerMoving;

    private void Start()
    {
        lastEncounterCheck = Time.time;
    }

    private void Update()
    {
        // Check for encounters when player is moving
        if (Time.time - lastEncounterCheck >= encounterCheckInterval)
        {
            CheckForEncounter();
            lastEncounterCheck = Time.time;
        }

        // Simple movement detection (you might want to use actual player movement)
        playerMoving = Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0;
    }

    private void CheckForEncounter()
    {
        if (!playerMoving) return;

        float encounterChance = baseEncounterChance;

        // Modify chance based on various factors
        encounterChance *= GetWorldModifier();
        encounterChance *= GetAreaModifier();
        encounterChance *= GetTimeModifier();

        if (Random.value < encounterChance)
        {
            TriggerEncounter();
        }
    }

    private float GetWorldModifier()
    {
        // Different worlds have different encounter rates
        switch (currentWorld)
        {
            case WorldType.Medieval: return 1.2f; // More creatures in forests
            case WorldType.Modern: return 0.8f; // Urban areas have fewer wild creatures
            case WorldType.Futuristic: return 1.0f; // Balanced
            default: return 1.0f;
        }
    }

    private float GetAreaModifier()
    {
        if (string.IsNullOrWhiteSpace(currentArea))
            return 1.0f;

        // Different areas have different densities
        switch (currentArea.ToLower())
        {
            case "tenya - primeira vila": return 0.9f;
            case "várzea dos antepassados": return 1.0f;
            case "ruínas do olho celeste": return 1.15f;
            case "templo da antiguidade": return 1.25f;
            case "torre do clérigo": return 1.35f;
            case "covil da fenda": return 1.5f;
            case "floresta encantada": return 1.5f;
            case "montanhas": return 1.3f;
            case "favela digital": return 1.2f;
            case "laboratórios abandonados": return 1.4f;
            case "rede neural": return 1.1f;
            case "câmara quântica": return 1.6f;
            default: return 1.0f;
        }
    }

    private float GetTimeModifier()
    {
        // Encounters more likely at night or in certain conditions
        // This is a simple example - you could expand this
        return 1.0f;
    }

    private void TriggerEncounter()
    {
        var creature = CreatureDatabase.Instance.GetRandomCreatureForArea(currentArea, currentWorld);

        if (creature != null)
        {
            Debug.Log($"Encontrou uma criatura: {creature.creatureName}!");
            // Here you would transition to capture scene or show encounter UI
            CaptureManager.Instance.StartCapture(creature);
        }
    }

    /// <summary>
    /// Manually set the current area for encounter calculations
    /// </summary>
    public void SetCurrentArea(string areaName, WorldType worldType)
    {
        currentArea = areaName;
        currentWorld = worldType;
    }
}