using System.Collections.Generic;
using UnityEngine;

public class CardDatabase : MonoBehaviour
{
    public static CardDatabase Instance { get; private set; }

    [Header("Card Collections")]
    public Card[] allCards;
    public Card[] medievalCards;
    public Card[] modernCards;
    public Card[] futuristicCards;

    [Header("Card Collections by Rarity")]
    public Card[] commonCards;
    public Card[] rareCards;
    public Card[] legendaryCards;

    private Dictionary<int, Card> cardDictionary = new Dictionary<int, Card>();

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
        // Cria um dicionário para acesso rápido por ID
        foreach (var card in allCards)
        {
            // Usando GetInstanceID() como ID temporário
            // Em produção, você deveria ter IDs únicos para cada carta
            cardDictionary[card.GetInstanceID()] = card;
        }
    }

    /// <summary>
    /// Retorna uma carta pelo ID
    /// </summary>
    public Card GetCardById(int id)
    {
        return cardDictionary.TryGetValue(id, out Card card) ? card : null;
    }

    /// <summary>
    /// Retorna cartas disponíveis para o tier atual do jogador
    /// </summary>
    public List<Card> GetAvailableCards()
    {
        List<Card> available = new List<Card>();
        int currentTier = ProgressionManager.Instance.currentTier;

        foreach (var card in allCards)
        {
            if (card.tier <= currentTier)
            {
                available.Add(card);
            }
        }

        return available;
    }

    /// <summary>
    /// Retorna cartas de um mundo específico
    /// </summary>
    public List<Card> GetCardsByWorld(WorldType worldType)
    {
        Card[] worldCards = worldType switch
        {
            WorldType.Medieval => medievalCards,
            WorldType.Modern => modernCards,
            WorldType.Futuristic => futuristicCards,
            _ => allCards
        };

        return new List<Card>(worldCards);
    }

    /// <summary>
    /// Retorna cartas de uma raridade específica
    /// </summary>
    public List<Card> GetCardsByRarity(Rarity rarity)
    {
        Card[] rarityCards = rarity switch
        {
            Rarity.Common => commonCards,
            Rarity.Rare => rareCards,
            Rarity.Legendary => legendaryCards,
            _ => allCards
        };

        return new List<Card>(rarityCards);
    }

    /// <summary>
    /// Retorna cartas com uma natureza específica
    /// </summary>
    public List<Card> GetCardsByNatureza(Natureza natureza)
    {
        List<Card> matchingCards = new List<Card>();

        foreach (var card in allCards)
        {
            if (System.Array.Exists(card.naturezas, n => n == natureza))
            {
                matchingCards.Add(card);
            }
        }

        return matchingCards;
    }

    /// <summary>
    /// Busca cartas por nome (para debug/cheats)
    /// </summary>
    public Card GetCardByName(string name)
    {
        foreach (var card in allCards)
        {
            if (card.cardName.ToLower().Contains(name.ToLower()))
            {
                return card;
            }
        }
        return null;
    }

    /// <summary>
    /// Retorna uma carta aleatória de um tier específico
    /// </summary>
    public Card GetRandomCard(int tier)
    {
        List<Card> tierCards = new List<Card>();

        foreach (var card in allCards)
        {
            if (card.tier == tier)
            {
                tierCards.Add(card);
            }
        }

        if (tierCards.Count == 0)
            return null;

        return tierCards[Random.Range(0, tierCards.Count)];
    }

    /// <summary>
    /// Salva quais cartas foram coletadas
    /// </summary>
    public void SaveCollectedCards(bool[] collectedStatus)
    {
        for (int i = 0; i < Mathf.Min(allCards.Length, collectedStatus.Length); i++)
        {
            allCards[i].isCollected = collectedStatus[i];
        }
    }

    /// <summary>
    /// Carrega quais cartas foram coletadas
    /// </summary>
    public bool[] LoadCollectedCards()
    {
        bool[] collectedStatus = new bool[allCards.Length];

        for (int i = 0; i < allCards.Length; i++)
        {
            collectedStatus[i] = allCards[i].isCollected;
        }

        return collectedStatus;
    }

    /// <summary>
    /// Retorna estatísticas da coleção
    /// </summary>
    public CollectionStats GetCollectionStats()
    {
        CollectionStats stats = new CollectionStats();

        foreach (var card in allCards)
        {
            if (card.isCollected)
            {
                stats.collectedCount++;

                switch (card.rarity)
                {
                    case Rarity.Common:
                        stats.commonCollected++;
                        break;
                    case Rarity.Rare:
                        stats.rareCollected++;
                        break;
                    case Rarity.Legendary:
                        stats.legendaryCollected++;
                        break;
                }

                switch (card.worldOrigin)
                {
                    case WorldType.Medieval:
                        stats.medievalCollected++;
                        break;
                    case WorldType.Modern:
                        stats.modernCollected++;
                        break;
                    case WorldType.Futuristic:
                        stats.futuristicCollected++;
                        break;
                }
            }
        }

        stats.totalCount = allCards.Length;
        stats.collectionPercentage = (float)stats.collectedCount / stats.totalCount * 100f;

        return stats;
    }

    /// <summary>
    /// Adiciona uma carta à coleção do jogador (para marketplace/captura)
    /// </summary>
    public void AddCard(Card card)
    {
        if (card != null && DeckManager.Instance != null)
        {
            DeckManager.Instance.AddCardToEquipped(card);
            Debug.Log($"Carta '{card.cardName}' adicionada à coleção");
        }
    }

    /// <summary>
    /// Remove uma carta da coleção do jogador (para listar no marketplace)
    /// </summary>
    public void RemoveCard(Card card)
    {
        if (card != null && DeckManager.Instance != null)
        {
            DeckManager.Instance.RemoveCardFromEquipped(card);
            Debug.Log($"Carta '{card.cardName}' removida da coleção");
        }
    }
}

public class CollectionStats
{
    public int totalCount;
    public int collectedCount;
    public float collectionPercentage;

    public int commonCollected;
    public int rareCollected;
    public int legendaryCollected;

    public int medievalCollected;
    public int modernCollected;
    public int futuristicCollected;
}