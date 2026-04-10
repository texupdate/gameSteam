using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NPCMarket : MonoBehaviour
{
    [Header("NPC Info")]
    public string npcName = "Mercador Ambulante";
    public string npcId;
    public WorldType worldType;

    [Header("Market Configuration")]
    [SerializeField] private int minTier = 1;
    [SerializeField] private int maxTier = 2;
    [SerializeField] private int maxStockPerCard = 3;
    [SerializeField] private int basePricePerTier = 100; // Tier 1 = 100, Tier 2 = 200, etc

    [Header("Stock Management")]
    private Dictionary<Card, int> inventory = new Dictionary<Card, int>();
    private List<Card> availableCards = new List<Card>();

    public UnityEvent onInventoryChanged;
    public UnityEvent<Card, int> onBuyCard;
    public UnityEvent<Card, long> onSellCard;

    private void Start()
    {
        if (string.IsNullOrEmpty(npcId))
        {
            npcId = $"{npcName}_{worldType}_{Random.Range(1000, 9999)}";
        }

        InitializeInventory();
    }

    private void InitializeInventory()
    {
        // Populate with available cards from CardDatabase
        if (CardDatabase.Instance != null)
        {
            var allCards = CardDatabase.Instance.GetAvailableCards();
            foreach (var card in allCards)
            {
                if (card.tier >= minTier && card.tier <= maxTier)
                {
                    int stock = Mathf.Min(maxStockPerCard, Random.Range(1, maxStockPerCard + 1));
                    inventory[card] = stock;
                    availableCards.Add(card);
                }
            }
        }

        Debug.Log($"[{npcName}] Inventário inicializado com {availableCards.Count} tipos de cartas");
    }

    /// <summary>
    /// Compra uma carta do NPC
    /// </summary>
    public bool BuyCard(Card card)
    {
        if (!inventory.ContainsKey(card) || inventory[card] <= 0)
        {
            Debug.Log($"[{npcName}] Carta {card.cardName} não disponível");
            return false;
        }

        long price = CalculatePrice(card);

        if (!Currency.Instance.HasCoins(price))
        {
            Debug.Log($"Moedas insuficientes. Necessário: {price}, Tem: {Currency.Instance.GetCoins()}");
            return false;
        }

        // Process transaction
        Currency.Instance.RemoveCoins(price);
        inventory[card]--;

        if (inventory[card] <= 0)
        {
            inventory.Remove(card);
            availableCards.Remove(card);
        }

        // Add card to player collection
        if (CardDatabase.Instance != null)
        {
            CardDatabase.Instance.AddCard(card);
        }

        onBuyCard?.Invoke(card, price);
        onInventoryChanged?.Invoke();

        Debug.Log($"Comprada carta {card.cardName} de {npcName} por {price} moedas");
        return true;
    }

    /// <summary>
    /// Vende uma carta para o NPC
    /// </summary>
    public bool SellCard(Card card)
    {
        long sellPrice = CalculatePrice(card) / 4; // NPC compra por 1/4 do preço

        Currency.Instance.AddCoins(sellPrice);

        onSellCard?.Invoke(card, sellPrice);

        Debug.Log($"Vendida carta {card.cardName} para {npcName} por {sellPrice} moedas");
        return true;
    }

    private long CalculatePrice(Card card)
    {
        // Base price = tier * basePricePerTier
        long price = card.tier * basePricePerTier;

        // Adjust by rarity
        switch (card.rarity)
        {
            case Rarity.Common:
                return price;
            case Rarity.Rare:
                return Mathf.RoundToInt(price * 2.5f);
            case Rarity.Legendary:
                return Mathf.RoundToInt(price * 5f);
            case Rarity.Special:
                return Mathf.RoundToInt(price * 7.5f);
            default:
                return price;
        }
    }

    /// <summary>
    /// Retorna todas as cartas disponíveis
    /// </summary>
    public List<Card> GetAvailableCards()
    {
        return new List<Card>(availableCards);
    }

    /// <summary>
    /// Verifica quantidade em estoque de uma carta
    /// </summary>
    public int GetStock(Card card)
    {
        return inventory.ContainsKey(card) ? inventory[card] : 0;
    }

    /// <summary>
    /// Reseta o inventário (simula novo dia)
    /// </summary>
    public void ResetInventory()
    {
        inventory.Clear();
        availableCards.Clear();
        InitializeInventory();
        onInventoryChanged?.Invoke();
    }
}