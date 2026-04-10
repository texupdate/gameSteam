using UnityEngine;

[CreateAssetMenu(fileName = "NewCreature", menuName = "Soul Dust/Creature")]
public class Creature : ScriptableObject
{
    [Header("Basic Info")]
    public string uniqueCreatureId;
    [Tooltip("Código curto da espécie (ex: FIRE_WISP)")]
    public string speciesCode = "SPECIES";
    [Min(1)] public int variationNumber = 1;
    [Range(1, 5)] public int tier = 1;
    public string creatureName;
    public string description;
    public Sprite artwork;
    public WorldType worldOrigin;
    public bool isHybrid;
    public bool isTripleHybrid;

    [Header("Stats")]
    public int maxVigor; // Health for capture
    public int attack;
    public int defense;

    [Header("Naturezas")]
    public Natureza[] naturezas; // Up to 2 elemental types

    [Header("Capture")]
    public int captureDifficulty; // 1-5, affects success rate
    public Card generatedCard; // The card created from this creature

    [Header("Encounter")]
    public float encounterRate; // Chance to appear in wild areas
    public string[] habitats; // Areas where this creature can be found

    // Capture success calculation
    public float GetCaptureSuccessRate(int playerLevel, Natureza[] playerNatures)
    {
        float baseRate = 0.3f + (playerLevel * 0.02f); // 30% + 2% per level

        // Bonus for nature compatibility
        foreach (var creatureNature in naturezas)
        {
            foreach (var playerNature in playerNatures)
            {
                if (NatureSystem.HasAdvantage(playerNature, creatureNature))
                {
                    baseRate += 0.1f; // +10% for each advantage
                }
            }
        }

        // Difficulty modifier
        baseRate -= (captureDifficulty - 1) * 0.05f; // -5% per difficulty level above 1

        return Mathf.Clamp(baseRate, 0.1f, 0.9f); // Min 10%, Max 90%
    }

    public string GetOrCreateUniqueId()
    {
        if (!string.IsNullOrWhiteSpace(uniqueCreatureId))
            return uniqueCreatureId;

        string worldCode = worldOrigin switch
        {
            WorldType.Medieval => "W1",
            WorldType.Modern => "W2",
            WorldType.Futuristic => "W3",
            _ => "W0"
        };

        string safeSpeciesCode = string.IsNullOrWhiteSpace(speciesCode)
            ? "SPECIES"
            : speciesCode.Trim().ToUpperInvariant();

        uniqueCreatureId = $"{worldCode}_{safeSpeciesCode}_T{tier}_V{variationNumber:00}";
        return uniqueCreatureId;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (variationNumber < 1) variationNumber = 1;
        if (tier < 1) tier = 1;
        if (tier > 5) tier = 5;

        if (!string.IsNullOrWhiteSpace(speciesCode))
            speciesCode = speciesCode.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(uniqueCreatureId))
            GetOrCreateUniqueId();
    }
#endif
}