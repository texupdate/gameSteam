using System.Collections.Generic;
using UnityEngine;

public class CreatureDatabase : MonoBehaviour
{
    public static CreatureDatabase Instance { get; private set; }

    [Header("Creature Collections")]
    public List<Creature> allCreatures = new List<Creature>();
    public List<Creature> medievalCreatures = new List<Creature>();
    public List<Creature> modernCreatures = new List<Creature>();
    public List<Creature> futuristicCreatures = new List<Creature>();
    private Dictionary<string, Creature> creaturesById = new Dictionary<string, Creature>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeDatabase();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeDatabase()
    {
        // This would normally load from Resources or be populated in editor
        // For now, we'll create some example creatures programmatically

        CreateExampleCreatures();
        BuildIdIndex();
        CategorizeCreatures();
    }

    private void CreateExampleCreatures()
    {
        // Medieval Creatures
        Creature dragon = ScriptableObject.CreateInstance<Creature>();
        dragon.creatureName = "Dragão Menor";
        dragon.description = "Uma criatura antiga com escamas vermelhas e asas poderosas";
        dragon.worldOrigin = WorldType.Medieval;
        dragon.maxVigor = 50;
        dragon.attack = 15;
        dragon.defense = 12;
        dragon.naturezas = new Natureza[] { Natureza.Fogo, Natureza.Aereo };
        dragon.captureDifficulty = 3;
        dragon.encounterRate = 0.1f;
        dragon.habitats = new string[] { "Floresta Encantada", "Montanhas" };
        dragon.speciesCode = "DRAGAO_MENOR";
        dragon.tier = 1;
        dragon.variationNumber = 1;
        dragon.GetOrCreateUniqueId();
        allCreatures.Add(dragon);

        Creature fairy = ScriptableObject.CreateInstance<Creature>();
        fairy.creatureName = "Fada da Floresta";
        fairy.description = "Uma criatura etérea que protege a natureza";
        fairy.worldOrigin = WorldType.Medieval;
        fairy.maxVigor = 30;
        fairy.attack = 8;
        fairy.defense = 6;
        fairy.naturezas = new Natureza[] { Natureza.Arcano, Natureza.Luz };
        fairy.captureDifficulty = 2;
        fairy.encounterRate = 0.15f;
        fairy.habitats = new string[] { "Floresta Encantada", "Bosques Antigos" };
        fairy.speciesCode = "FADA_FLORESTA";
        fairy.tier = 1;
        fairy.variationNumber = 1;
        fairy.GetOrCreateUniqueId();
        allCreatures.Add(fairy);

        // Modern Creatures
        Creature cyborg = ScriptableObject.CreateInstance<Creature>();
        cyborg.creatureName = "Ciborgue Selvagem";
        cyborg.description = "Uma máquina orgânica que escapou dos laboratórios";
        cyborg.worldOrigin = WorldType.Modern;
        cyborg.maxVigor = 45;
        cyborg.attack = 12;
        cyborg.defense = 18;
        cyborg.naturezas = new Natureza[] { Natureza.Mecanico, Natureza.Eletrico };
        cyborg.captureDifficulty = 3;
        cyborg.encounterRate = 0.12f;
        cyborg.habitats = new string[] { "Favela Digital", "Laboratórios Abandonados" };
        cyborg.speciesCode = "CIBORGUE_SEL";
        cyborg.tier = 3;
        cyborg.variationNumber = 1;
        cyborg.GetOrCreateUniqueId();
        allCreatures.Add(cyborg);

        // Futuristic Creatures
        Creature entity = ScriptableObject.CreateInstance<Creature>();
        entity.creatureName = "Entidade Digital";
        entity.description = "Uma consciência artificial que ganhou forma física";
        entity.worldOrigin = WorldType.Futuristic;
        entity.maxVigor = 40;
        entity.attack = 10;
        entity.defense = 8;
        entity.naturezas = new Natureza[] { Natureza.Eletrico, Natureza.Psiquico };
        entity.captureDifficulty = 4;
        entity.encounterRate = 0.08f;
        entity.habitats = new string[] { "Rede Neural", "Câmara Quântica" };
        entity.speciesCode = "ENTIDADE_DIGITAL";
        entity.tier = 3;
        entity.variationNumber = 1;
        entity.GetOrCreateUniqueId();
        allCreatures.Add(entity);
    }

    private void BuildIdIndex()
    {
        creaturesById.Clear();

        foreach (var creature in allCreatures)
        {
            if (creature == null) continue;

            string id = creature.GetOrCreateUniqueId();
            if (creaturesById.ContainsKey(id))
            {
                Debug.LogError($"[CreatureDatabase] ID duplicado detectado: {id}");
                continue;
            }

            creaturesById.Add(id, creature);
        }
    }

    private void CategorizeCreatures()
    {
        medievalCreatures.Clear();
        modernCreatures.Clear();
        futuristicCreatures.Clear();

        foreach (var creature in allCreatures)
        {
            switch (creature.worldOrigin)
            {
                case WorldType.Medieval:
                    medievalCreatures.Add(creature);
                    break;
                case WorldType.Modern:
                    modernCreatures.Add(creature);
                    break;
                case WorldType.Futuristic:
                    futuristicCreatures.Add(creature);
                    break;
            }
        }
    }

    /// <summary>
    /// Retorna criaturas disponíveis para captura em um mundo específico
    /// </summary>
    public List<Creature> GetCreaturesForWorld(WorldType worldType)
    {
        switch (worldType)
        {
            case WorldType.Medieval:
                return medievalCreatures;
            case WorldType.Modern:
                return modernCreatures;
            case WorldType.Futuristic:
                return futuristicCreatures;
            default:
                return allCreatures;
        }
    }

    /// <summary>
    /// Retorna uma criatura aleatória baseada na taxa de encontro
    /// </summary>
    public Creature GetRandomCreatureForArea(string areaName, WorldType worldType)
    {
        var availableCreatures = GetCreaturesForWorld(worldType);
        var validCreatures = new List<Creature>();
        int currentTier = ProgressionManager.Instance != null ? ProgressionManager.Instance.currentTier : 1;

        foreach (var creature in availableCreatures)
        {
            if (creature.tier > currentTier)
                continue;

            bool hasHabitat = System.Array.Exists(creature.habitats,
                h => string.Equals(h, areaName, System.StringComparison.OrdinalIgnoreCase));

            if (hasHabitat)
            {
                // Add creature multiple times based on encounter rate
                int weight = Mathf.RoundToInt(creature.encounterRate * 100);
                for (int i = 0; i < weight; i++)
                {
                    validCreatures.Add(creature);
                }
            }
        }

        if (validCreatures.Count > 0)
        {
            return validCreatures[Random.Range(0, validCreatures.Count)];
        }

        return null;
    }

    public Creature GetCreatureById(string creatureId)
    {
        if (string.IsNullOrWhiteSpace(creatureId))
            return null;

        return creaturesById.TryGetValue(creatureId, out var creature) ? creature : null;
    }

    public List<string> GetAllCreatureIds()
    {
        return new List<string>(creaturesById.Keys);
    }
}