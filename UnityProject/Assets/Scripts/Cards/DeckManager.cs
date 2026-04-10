using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    public static DeckManager Instance { get; private set; }

    [Header("Deck Configuration")]
    public int maxEquippedCards = 9;
    public int maxActiveCards = 6;
    public int maxReserveCards = 3;

    [Header("Current Deck")]
    public List<Card> equippedCards = new List<Card>();
    public List<Card> activeCards = new List<Card>();
    public List<Card> reserveCards = new List<Card>();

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

    /// <summary>
    /// Adiciona uma carta ao deck equipado
    /// </summary>
    public bool AddCardToEquipped(Card card)
    {
        if (equippedCards.Count >= maxEquippedCards)
        {
            Debug.LogWarning("Deck equipado está cheio!");
            return false;
        }

        if (!ProgressionManager.Instance.IsTierUnlocked(card.tier))
        {
            Debug.LogWarning($"Tier {card.tier} não está desbloqueado ainda!");
            return false;
        }

        equippedCards.Add(card);
        UpdateActiveCards();
        return true;
    }

    /// <summary>
    /// Remove uma carta do deck equipado
    /// </summary>
    public bool RemoveCardFromEquipped(Card card)
    {
        if (equippedCards.Remove(card))
        {
            UpdateActiveCards();
            return true;
        }
        return false;
    }

    /// <summary>
    /// Atualiza as cartas ativas baseado nas equipadas
    /// </summary>
    private void UpdateActiveCards()
    {
        activeCards.Clear();
        reserveCards.Clear();

        // Primeiras 6 cartas vão para ativas
        for (int i = 0; i < Mathf.Min(equippedCards.Count, maxActiveCards); i++)
        {
            activeCards.Add(equippedCards[i]);
        }

        // Próximas 3 vão para reserva
        for (int i = maxActiveCards; i < Mathf.Min(equippedCards.Count, maxActiveCards + maxReserveCards); i++)
        {
            reserveCards.Add(equippedCards[i]);
        }
    }

    /// <summary>
    /// Troca uma carta ativa por uma da reserva
    /// </summary>
    public bool SwapActiveCard(Card activeCard, Card reserveCard)
    {
        if (!activeCards.Contains(activeCard) || !reserveCards.Contains(reserveCard))
            return false;

        int activeIndex = activeCards.IndexOf(activeCard);
        int reserveIndex = reserveCards.IndexOf(reserveCard);

        activeCards[activeIndex] = reserveCard;
        reserveCards[reserveIndex] = activeCard;

        return true;
    }

    /// <summary>
    /// Verifica se o deck está válido para combate
    /// </summary>
    public bool IsDeckValidForCombat()
    {
        return activeCards.Count >= 3; // Mínimo de 3 cartas para combate
    }

    /// <summary>
    /// Calcula o poder total do deck
    /// </summary>
    public int GetDeckPower()
    {
        int totalPower = 0;
        foreach (var card in equippedCards)
        {
            totalPower += card.TotalPower;
        }
        return totalPower;
    }

    /// <summary>
    /// Retorna cartas disponíveis para o tier atual
    /// </summary>
    public List<Card> GetAvailableCardsForCurrentTier(Card[] allCards)
    {
        List<Card> availableCards = new List<Card>();
        int currentTier = ProgressionManager.Instance.currentTier;

        foreach (var card in allCards)
        {
            if (card.tier <= currentTier)
            {
                availableCards.Add(card);
            }
        }

        return availableCards;
    }

    /// <summary>
    /// Salva a configuração do deck
    /// </summary>
    public void SaveDeck()
    {
        List<int> equippedIds = new List<int>();
        foreach (var card in equippedCards)
        {
            // Assumindo que cada carta tem um ID único
            // Você precisará implementar um sistema de IDs para as cartas
            equippedIds.Add(card.GetInstanceID());
        }

        string equippedString = string.Join(",", equippedIds);
        PlayerPrefs.SetString("EquippedDeck", equippedString);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Carrega a configuração do deck
    /// </summary>
    public void LoadDeck(Card[] allCards)
    {
        string equippedString = PlayerPrefs.GetString("EquippedDeck", "");
        if (string.IsNullOrEmpty(equippedString))
            return;

        string[] equippedIds = equippedString.Split(',');
        equippedCards.Clear();

        foreach (string idStr in equippedIds)
        {
            if (int.TryParse(idStr, out int id))
            {
                // Você precisará implementar um sistema para encontrar cartas por ID
                // Por enquanto, isso é um placeholder
                // Card card = FindCardById(allCards, id);
                // if (card != null) equippedCards.Add(card);
            }
        }

        UpdateActiveCards();
    }

    /// <summary>
    /// Limpa o deck completamente
    /// </summary>
    public void ClearDeck()
    {
        equippedCards.Clear();
        activeCards.Clear();
        reserveCards.Clear();
    }

    /// <summary>
    /// Obtém estatísticas do deck
    /// </summary>
    public DeckStats GetDeckStats()
    {
        DeckStats stats = new DeckStats();

        foreach (var card in equippedCards)
        {
            stats.totalStrength += card.strength;
            stats.totalAttack += card.attack;
            stats.totalDefense += card.defense;
            stats.totalAgility += card.agility;
            stats.totalManaCost += card.manaCost;

            // Conta naturezas
            foreach (var natureza in card.naturezas)
            {
                if (!stats.naturezaCount.ContainsKey(natureza))
                    stats.naturezaCount[natureza] = 0;
                stats.naturezaCount[natureza]++;
            }
        }

        stats.averageTier = equippedCards.Count > 0 ?
            (float)equippedCards.Sum(c => c.tier) / equippedCards.Count : 0;

        return stats;
    }
}

public class DeckStats
{
    public int totalStrength;
    public int totalAttack;
    public int totalDefense;
    public int totalAgility;
    public int totalManaCost;
    public float averageTier;
    public Dictionary<Natureza, int> naturezaCount = new Dictionary<Natureza, int>();
}