using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class OnlineMarketManager : MonoBehaviour
{
    public static OnlineMarketManager Instance { get; private set; }

    [Header("Market Rules")]
    [SerializeField] private long minPrice = 50;
    [SerializeField] private long maxPrice = 10000;
    [SerializeField] private int maxListingsPerPlayer = 20;
    [SerializeField] private int maxTransactionsPerDay = 50;
    [SerializeField] private float transactionFeePercent = 0.1f; // 10%

    [Header("Player Info")]
    private string playerId; // Deve ser definido pelo GameManager
    private int playerReputation = 5; // 1-5 stars
    private int transactionsToday = 0;

    [Header("Market Data")]
    private List<MarketItem> activeListings = new List<MarketItem>();
    private Dictionary<string, PlayerReputation> playerReputations = new Dictionary<string, PlayerReputation>();

    public UnityEvent<MarketItem> onItemListed;
    public UnityEvent<MarketItem> onItemSold;
    public UnityEvent<MarketItem> onItemExpired;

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
        // Generate unique player ID if not set
        if (string.IsNullOrEmpty(playerId))
        {
            playerId = $"PLAYER_{System.Guid.NewGuid().ToString().Substring(0, 8)}";
        }

        // Load player reputation
        LoadPlayerReputation();
    }

    /// <summary>
    /// Lista uma carta para venda no marketplace
    /// </summary>
    public bool ListCard(Card card, long price)
    {
        // Validações
        if (price < minPrice || price > maxPrice)
        {
            Debug.LogWarning($"Preço {price} fora do intervalo [{minPrice}, {maxPrice}]");
            return false;
        }

        if (activeListings.FindAll(m => m.sellerId == playerId).Count >= maxListingsPerPlayer)
        {
            Debug.LogWarning($"Limite de {maxListingsPerPlayer} listagens atingido");
            return false;
        }

        if (playerReputation < 2)
        {
            Debug.LogWarning("Reputação muito baixa para vender");
            return false;
        }

        // Remover da coleção do jogador
        if (CardDatabase.Instance != null)
        {
            CardDatabase.Instance.RemoveCard(card);
        }

        // Criar item de marketplace
        MarketItem item = new MarketItem(card, price, playerId);
        activeListings.Add(item);

        onItemListed?.Invoke(item);
        Debug.Log($"Carta {card.cardName} listada por {price} moedas");

        return true;
    }

    /// <summary>
    /// Compra uma carta do marketplace
    /// </summary>
    public bool BuyCard(MarketItem item)
    {
        // Validações
        if (item.buyerId != "" || item.IsExpired())
        {
            Debug.LogWarning("Item não está mais disponível");
            return false;
        }

        if (!Currency.Instance.HasCoins(item.price))
        {
            Debug.LogWarning("Moedas insuficientes");
            return false;
        }

        if (transactionsToday >= maxTransactionsPerDay)
        {
            Debug.LogWarning("Limite de transações diárias atingido");
            return false;
        }

        // Process transaction
        Currency.Instance.RemoveCoins(item.price);

        long sellerEarnings = item.GetSellerEarnings();
        long fee = item.GetTransactionFee();

        // Adicionar carta ao inventário do comprador
        if (CardDatabase.Instance != null)
        {
            CardDatabase.Instance.AddCard(item.card);
        }

        // Marcar como vendida
        item.buyerId = playerId;
        item.isActive = false;

        // Update reputations
        UpdateReputation(item.sellerId, 1); // Seller gets +1 star
        transactionsToday++;

        onItemSold?.Invoke(item);
        Debug.Log($"Comprada carta {item.card.cardName} de {item.sellerId} por {item.price} moedas");

        return true;
    }

    /// <summary>
    /// Cancela uma listagem ativa
    /// </summary>
    public bool CancelListing(MarketItem item)
    {
        if (!activeListings.Contains(item) || item.sellerId != playerId)
        {
            Debug.LogWarning("Não é possível cancelar esta listagem");
            return false;
        }

        // Retornar carta ao inventário
        if (CardDatabase.Instance != null)
        {
            CardDatabase.Instance.AddCard(item.card);
        }

        activeListings.Remove(item);
        Debug.Log($"Listagem de {item.card.cardName} cancelada");

        return true;
    }

    /// <summary>
    /// Busca itens no marketplace
    /// </summary>
    public List<MarketItem> SearchItems(int? tier = null, Natureza? natureza = null, long? maxPrice = null)
    {
        List<MarketItem> results = new List<MarketItem>();

        foreach (var item in activeListings)
        {
            if (!item.isActive || item.IsExpired()) continue;

            if (tier != null && item.card.tier != tier) continue;
            if (natureza != null && !System.Array.Exists(item.card.naturezas, n => n == natureza)) continue;
            if (maxPrice != null && item.price > maxPrice) continue;

            results.Add(item);
        }

        // Sort by price (ascending)
        results.Sort((a, b) => a.price.CompareTo(b.price));

        return results;
    }

    /// <summary>
    /// Retorna todos os itens ativos
    /// </summary>
    public List<MarketItem> GetAllListings()
    {
        // Remove expired items
        activeListings.RemoveAll(m => m.IsExpired());

        return new List<MarketItem>(activeListings);
    }

    /// <summary>
    /// Oferece um preço diferente pelo item
    /// </summary>
    public bool MakeOffer(MarketItem item, long offerPrice)
    {
        if (!item.isActive || item.IsExpired())
        {
            return false;
        }

        // Create counter offer (simplificado - implementar sistema mais robusto se necessário)
        Debug.Log($"Oferta de {offerPrice} moedas enviada para {item.sellerId}");
        return true;
    }

    /// <summary>
    /// Atualiza reputação do jogador
    /// </summary>
    private void UpdateReputation(string playerId, int delta)
    {
        if (!playerReputations.ContainsKey(playerId))
        {
            playerReputations[playerId] = new PlayerReputation { playerId = playerId, stars = 5 };
        }

        playerReputations[playerId].stars = Mathf.Clamp(playerReputations[playerId].stars + delta, 1, 5);

        if (playerId == this.playerId)
        {
            playerReputation = playerReputations[playerId].stars;
        }
    }

    /// <summary>
    /// Retorna reputação de um jogador
    /// </summary>
    public int GetPlayerReputation(string playerId)
    {
        return playerReputations.ContainsKey(playerId) ? playerReputations[playerId].stars : 5;
    }

    private void LoadPlayerReputation()
    {
        if (!playerReputations.ContainsKey(playerId))
        {
            playerReputations[playerId] = new PlayerReputation { playerId = playerId, stars = 5 };
        }
        playerReputation = playerReputations[playerId].stars;
    }

    // Helper class for reputation tracking
    [System.Serializable]
    public class PlayerReputation
    {
        public string playerId;
        public int stars = 5;
        public int successfulSales = 0;
        public int fraudComplaints = 0;
    }
}