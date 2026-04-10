using UnityEngine;

/// <summary>
/// Runa mágica - Representação de uma runa do jogo
/// </summary>
[System.Serializable]
public class Runa
{
    public int runaIndex;
    public string runaName;
    public Constants.WorldType worldType;
    public string description;
    public bool isDiscovered = false;
    public bool isActivated = false;
    public int[] requiredCardIndices; // Índices das cartas necessárias
    public int manaBonus = 0;
    public int attributeBonus = 0;
}

/// <summary>
/// Gerenciador de runas do jogo
/// </summary>
public class RunaManager : MonoBehaviour
{
    public static RunaManager Instance { get; private set; }

    [SerializeField] private Runa[] runas = new Runa[9]; // 9 runas no total

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeRunas();
    }

    private void InitializeRunas()
    {
        // Medieval Runas
        runas[0] = new Runa
        {
            runaIndex = 0,
            runaName = "Runa da Força",
            worldType = Constants.WorldType.Medieval,
            description = "Aumenta poder de ataque",
            attributeBonus = 5
        };

        runas[1] = new Runa
        {
            runaIndex = 1,
            runaName = "Runa da Sabedoria",
            worldType = Constants.WorldType.Medieval,
            description = "Aumenta inteligência",
            attributeBonus = 5
        };

        runas[2] = new Runa
        {
            runaIndex = 2,
            runaName = "Runa da Proteção",
            worldType = Constants.WorldType.Medieval,
            description = "Aumenta defesa",
            attributeBonus = 5
        };

        // Modern Runas
        runas[3] = new Runa
        {
            runaIndex = 3,
            runaName = "Runa do Progresso",
            worldType = Constants.WorldType.Modern,
            description = "Acelera ganho de XP",
            attributeBonus = 10
        };

        runas[4] = new Runa
        {
            runaIndex = 4,
            runaName = "Runa da Conexão",
            worldType = Constants.WorldType.Modern,
            description = "Facilita comunicação",
            manaBonus = 10
        };

        runas[5] = new Runa
        {
            runaIndex = 5,
            runaName = "Runa da Transformação",
            worldType = Constants.WorldType.Modern,
            description = "Permite mudanças de forma",
            attributeBonus = 15
        };

        // Futuristic Runas
        runas[6] = new Runa
        {
            runaIndex = 6,
            runaName = "Runa da Evolução",
            worldType = Constants.WorldType.Futuristic,
            description = "Aumenta todos os atributos",
            attributeBonus = 20
        };

        runas[7] = new Runa
        {
            runaIndex = 7,
            runaName = "Runa da Imortalidade",
            worldType = Constants.WorldType.Futuristic,
            description = "Reduz dano recebido",
            attributeBonus = 25
        };

        runas[8] = new Runa
        {
            runaIndex = 8,
            runaName = "Runa da Transcendência",
            worldType = Constants.WorldType.Futuristic,
            description = "Poder supremo",
            manaBonus = 50,
            attributeBonus = 50
        };
    }

    public void DiscoverRuna(int runaIndex)
    {
        if (runaIndex >= 0 && runaIndex < runas.Length)
        {
            runas[runaIndex].isDiscovered = true;
            Debug.Log($"Runa descoberta: {runas[runaIndex].runaName}");
            EventManager.Instance?.TriggerRunaDiscovered(runaIndex);
        }
    }

    public void ActivateRuna(int runaIndex)
    {
        if (runaIndex >= 0 && runaIndex < runas.Length && runas[runaIndex].isDiscovered)
        {
            runas[runaIndex].isActivated = true;
            Debug.Log($"Runa ativada: {runas[runaIndex].runaName}");
            EventManager.Instance?.TriggerRunaActivated(runaIndex);
        }
    }

    public Runa GetRuna(int index)
    {
        if (index >= 0 && index < runas.Length)
        {
            return runas[index];
        }
        return null;
    }

    public int GetTotalRunasDiscovered()
    {
        int count = 0;
        foreach (Runa runa in runas)
        {
            if (runa.isDiscovered) count++;
        }
        return count;
    }

    public int GetTotalRunasActivated()
    {
        int count = 0;
        foreach (Runa runa in runas)
        {
            if (runa.isActivated) count++;
        }
        return count;
    }
}