using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AncientWorldArea
{
    public string areaId;
    public string displayName;
    public bool isSacredPlace;
    public string runeId;
    [Range(0, 3)] public int requiredRunes;
    [Range(1, 5)] public int minTier;
    [Range(0.1f, 3f)] public float encounterModifier = 1f;
}

[CreateAssetMenu(fileName = "AncientWorldConfig", menuName = "Soul Dust/World/Ancient World Config")]
public class AncientWorldConfig : ScriptableObject
{
    public string worldId = "WORLD_1_ANCIENT";
    public string worldDisplayName = "Mundo 1: Era Antiga";
    public WorldType worldType = WorldType.Medieval;
    public string startAreaId = "TENYA";

    [Header("Sacred Runes")]
    public string rune1Id = "RUNA_PROTECAO";
    public string rune2Id = "RUNA_SABEDORIA";
    public string rune3Id = "RUNA_FENDA";

    [Header("Areas")]
    public List<AncientWorldArea> areas = new List<AncientWorldArea>();

    private void OnValidate()
    {
        if (areas == null)
            areas = new List<AncientWorldArea>();

        if (areas.Count == 0)
            BuildDefaultAreas();
    }

    [ContextMenu("Reset to default areas")]
    public void BuildDefaultAreas()
    {
        areas = new List<AncientWorldArea>
        {
            new AncientWorldArea
            {
                areaId = "TENYA",
                displayName = "Tenya - Primeira Vila",
                isSacredPlace = false,
                runeId = string.Empty,
                requiredRunes = 0,
                minTier = 1,
                encounterModifier = 0.85f
            },
            new AncientWorldArea
            {
                areaId = "VARZEA_ANTEPASSADOS",
                displayName = "Várzea dos Antepassados",
                isSacredPlace = false,
                runeId = string.Empty,
                requiredRunes = 0,
                minTier = 1,
                encounterModifier = 1.0f
            },
            new AncientWorldArea
            {
                areaId = "RUINAS_OLHO_CELESTE",
                displayName = "Ruínas do Olho Celeste",
                isSacredPlace = false,
                runeId = string.Empty,
                requiredRunes = 0,
                minTier = 2,
                encounterModifier = 1.15f
            },
            new AncientWorldArea
            {
                areaId = "TEMPLO_ANTIGUIDADE",
                displayName = "Templo da Antiguidade",
                isSacredPlace = true,
                runeId = "RUNA_PROTECAO",
                requiredRunes = 0,
                minTier = 2,
                encounterModifier = 1.2f
            },
            new AncientWorldArea
            {
                areaId = "TORRE_CLERIGO",
                displayName = "Torre do Clérigo",
                isSacredPlace = true,
                runeId = "RUNA_SABEDORIA",
                requiredRunes = 1,
                minTier = 3,
                encounterModifier = 1.3f
            },
            new AncientWorldArea
            {
                areaId = "COVIL_FENDA",
                displayName = "Covil da Fenda",
                isSacredPlace = true,
                runeId = "RUNA_FENDA",
                requiredRunes = 2,
                minTier = 4,
                encounterModifier = 1.45f
            }
        };
    }

    public AncientWorldArea GetArea(string areaId)
    {
        return areas.Find(a => a.areaId == areaId);
    }
}
