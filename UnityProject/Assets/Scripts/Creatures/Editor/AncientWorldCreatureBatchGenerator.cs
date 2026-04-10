#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class AncientWorldCreatureBatchGenerator
{
    private const string OutputFolder = "Assets/ScriptableObjects/Creatures/World1_Ancient";

    private static readonly int[] BaseTotalsByTier = { 92, 52, 36, 29, 23 };
    private static readonly int[] HybridVariationsPerTier = { 3, 2, 2, 1, 1 };

    private static readonly (string code, string name, Natureza nature)[] BaseSpecies =
    {
        ("FIRE_BEAST", "Fera de Fogo", Natureza.Fogo),
        ("WATER_BEAST", "Fera de Água", Natureza.Agua),
        ("BIO_BEAST", "Fera Biológica", Natureza.Biologico),
        ("EARTH_BEAST", "Fera Terrestre", Natureza.Terrestre),
        ("AIR_BEAST", "Fera Aérea", Natureza.Aereo),
        ("VENOM_BEAST", "Fera Venenosa", Natureza.Veneno),
        ("SHADOW_BEAST", "Fera Sombria", Natureza.Sombrio),
        ("LIGHT_BEAST", "Fera de Luz", Natureza.Luz),
        ("ICE_BEAST", "Fera de Gelo", Natureza.Gelo),
        ("ELEC_BEAST", "Fera Elétrica", Natureza.Eletrico),
        ("MECH_BEAST", "Fera Mecânica", Natureza.Mecanico),
        ("PSY_BEAST", "Fera Psíquica", Natureza.Psiquico),
        ("METAL_BEAST", "Fera Metálica", Natureza.Metal),
        ("ARCANE_BEAST", "Fera Arcana", Natureza.Arcano),
        ("RADIO_BEAST", "Fera Radioativa", Natureza.Radio),
        ("TOXIC_BEAST", "Fera Tóxica", Natureza.Toxico),
        ("DIVINE_BEAST", "Fera Divina", Natureza.Divino),
        ("GHOST_BEAST", "Fera Fantasma", Natureza.Fantasma),
    };

    private static readonly (string code, string name, Natureza a, Natureza b)[] HybridSpecies =
    {
        ("FLAMEWAVE", "Elemental Flamewave", Natureza.Fogo, Natureza.Agua),
        ("BURNING_VINE", "Burning Vine", Natureza.Fogo, Natureza.Biologico),
        ("MUD_GOLEM", "Mud Golem", Natureza.Agua, Natureza.Terrestre),
        ("WINGED_BEETLE", "Winged Beetle", Natureza.Biologico, Natureza.Aereo),
        ("POISON_EARTHWORM", "Poison Earthworm", Natureza.Terrestre, Natureza.Veneno),
        ("SHADOW_HAWK", "Shadow Hawk", Natureza.Aereo, Natureza.Sombrio),
        ("RADIANT_SERPENT", "Radiant Serpent", Natureza.Veneno, Natureza.Luz),
        ("DARK_EMBER", "Dark Ember", Natureza.Sombrio, Natureza.Fogo),
        ("HOLY_STREAM", "Holy Stream", Natureza.Luz, Natureza.Agua),
        ("ROOT_BEAST", "Root Beast", Natureza.Biologico, Natureza.Terrestre),
        ("LAVA_ROCK", "Lava Rock", Natureza.Fogo, Natureza.Terrestre),
        ("STORM_CLOUD", "Storm Cloud", Natureza.Agua, Natureza.Aereo),
        ("TOXIC_FLOWER", "Toxic Flower", Natureza.Biologico, Natureza.Veneno),
        ("GRAVE_SOIL", "Grave Soil", Natureza.Terrestre, Natureza.Sombrio),
        ("CELESTIAL_BIRD", "Celestial Bird", Natureza.Aereo, Natureza.Luz),
        ("NIGHT_VENOM", "Night Venom", Natureza.Veneno, Natureza.Sombrio),
        ("BLAZING_LIGHT", "Blazing Light", Natureza.Fogo, Natureza.Luz),
        ("AQUA_PLANT", "Aqua Plant", Natureza.Agua, Natureza.Biologico),
        ("SANDSTORM", "Sandstorm", Natureza.Terrestre, Natureza.Aereo),
        ("TWILIGHT_ENTITY", "Twilight Entity", Natureza.Sombrio, Natureza.Luz),
    };

    [MenuItem("Soul Dust/Creatures/Generate Ancient World Batch")]
    public static void GenerateAncientWorldCreatures()
    {
        EnsureFolderExists(OutputFolder);

        int created = 0;
        int skipped = 0;

        for (int tier = 1; tier <= 5; tier++)
        {
            int baseTotal = BaseTotalsByTier[tier - 1];
            int speciesCount = BaseSpecies.Length;
            int avg = baseTotal / speciesCount;
            int remainder = baseTotal % speciesCount;

            for (int i = 0; i < speciesCount; i++)
            {
                int variations = avg + (i < remainder ? 1 : 0);
                if (variations <= 0) continue;

                var baseSpec = BaseSpecies[i];
                for (int v = 1; v <= variations; v++)
                {
                    string id = BuildId(baseSpec.code, tier, v);
                    if (CreateCreatureAssetIfNotExists(
                        id,
                        baseSpec.name,
                        baseSpec.code,
                        tier,
                        v,
                        new[] { baseSpec.nature },
                        isHybrid: false,
                        isTripleHybrid: false)) created++;
                    else skipped++;
                }
            }

            int hybridVariations = HybridVariationsPerTier[tier - 1];
            foreach (var hybrid in HybridSpecies)
            {
                for (int v = 1; v <= hybridVariations; v++)
                {
                    string id = BuildId(hybrid.code, tier, v);
                    if (CreateCreatureAssetIfNotExists(
                        id,
                        hybrid.name,
                        hybrid.code,
                        tier,
                        v,
                        new[] { hybrid.a, hybrid.b },
                        isHybrid: true,
                        isTripleHybrid: false)) created++;
                    else skipped++;
                }
            }
        }

        string uniqueId = BuildId("FORCA_ANCESTRAL", 5, 1);
        if (CreateCreatureAssetIfNotExists(
            uniqueId,
            "Força Ancestral",
            "FORCA_ANCESTRAL",
            5,
            1,
            new[] { Natureza.Fogo, Natureza.Agua, Natureza.Biologico },
            isHybrid: true,
            isTripleHybrid: true)) created++;
        else skipped++;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[AncientWorldCreatureBatchGenerator] Criação concluída. Criados: {created}, Ignorados (já existiam): {skipped}. Pasta: {OutputFolder}");
    }

    private static bool CreateCreatureAssetIfNotExists(
        string id,
        string baseName,
        string speciesCode,
        int tier,
        int variation,
        Natureza[] natures,
        bool isHybrid,
        bool isTripleHybrid)
    {
        string fileName = $"{id}.asset";
        string path = Path.Combine(OutputFolder, fileName).Replace("\\", "/");

        if (AssetDatabase.LoadAssetAtPath<Creature>(path) != null)
            return false;

        var creature = ScriptableObject.CreateInstance<Creature>();
        creature.uniqueCreatureId = id;
        creature.speciesCode = speciesCode;
        creature.creatureName = $"{baseName} T{tier} V{variation:00}";
        creature.description = $"{baseName} (Tier {tier}, Variação {variation:00}) do Mundo Antigo.";
        creature.worldOrigin = WorldType.Medieval;
        creature.tier = tier;
        creature.variationNumber = variation;
        creature.isHybrid = isHybrid;
        creature.isTripleHybrid = isTripleHybrid;
        creature.naturezas = natures;

        // Atributos únicos por tier + variação + espécie
        int speciesHash = Mathf.Abs(speciesCode.GetHashCode()) % 7;
        creature.maxVigor = 30 + (tier * 12) + (variation * 2) + speciesHash;
        creature.attack = 6 + (tier * 4) + variation + (speciesHash % 3);
        creature.defense = 5 + (tier * 4) + (variation / 2) + (speciesHash % 2);
        creature.captureDifficulty = Mathf.Clamp(1 + tier + (isHybrid ? 1 : 0), 1, 5);
        creature.encounterRate = Mathf.Clamp01(0.18f - (tier * 0.02f) - (variation * 0.003f));
        creature.habitats = BuildHabitatsByTier(tier);

        AssetDatabase.CreateAsset(creature, path);
        EditorUtility.SetDirty(creature);
        return true;
    }

    private static string BuildId(string speciesCode, int tier, int variation)
    {
        return $"W1_{speciesCode}_T{tier}_V{variation:00}".ToUpperInvariant();
    }

    private static string[] BuildHabitatsByTier(int tier)
    {
        return tier switch
        {
            1 => new[] { "Bosque Inicial", "Ruínas Externas" },
            2 => new[] { "Cânion Antigo", "Templo Menor" },
            3 => new[] { "Areias Profundas", "Cripta da Areia" },
            4 => new[] { "Vale da Tempestade", "Santuário Quebrado" },
            5 => new[] { "Fenda do Cataclisma", "Altar Primordial" },
            _ => new[] { "Ermos" }
        };
    }

    private static void EnsureFolderExists(string folderPath)
    {
        string[] segments = folderPath.Split('/');
        string current = segments[0];

        for (int i = 1; i < segments.Length; i++)
        {
            string next = $"{current}/{segments[i]}";
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, segments[i]);
            }
            current = next;
        }
    }
}
#endif
