using UnityEngine;

/// <summary>
/// Representa uma carta do jogo
/// </summary>
[System.Serializable]
public class Card
{
    public int cardId;
    public string cardName;
    public string description;
    public Constants.WorldType origin;
    public int value; // Valor comercial
    public bool isMagic; // Se contém essência mágica
    public int runaIndex = -1; // Qual runa forma (se aplicável)

    public Card(int id, string name, Constants.WorldType origin)
    {
        this.cardId = id;
        this.cardName = name;
        this.origin = origin;
    }
}

/// <summary>
/// Gerenciador de cartas coletadas
/// </summary>
public class CardCollection : MonoBehaviour
{
    private Card[] allCards;
    private bool[] cardsCollected;

    private void Start()
    {
        InitializeCards();
    }

    private void InitializeCards()
    {
        // Criar todas as cartas possíveis
        // TODO: Expandir com todas as cartas do jogo

        allCards = new Card[]
        {
            new Card(0, "Espada Lendária", Constants.WorldType.Medieval),
            new Card(1, "Magia Arcana", Constants.WorldType.Medieval),
            new Card(2, "Escudo de Ouro", Constants.WorldType.Medieval),
            new Card(3, "Laser Desintegrante", Constants.WorldType.Modern),
            new Card(4, "Computador Quântico", Constants.WorldType.Modern),
            new Card(5, "Drone Vigilante", Constants.WorldType.Modern),
            new Card(6, "Cristal Energético", Constants.WorldType.Futuristic),
            new Card(7, "Teleportador", Constants.WorldType.Futuristic),
            new Card(8, "IA Suprema", Constants.WorldType.Futuristic),
        };

        cardsCollected = new bool[allCards.Length];
    }

    public void CollectCard(int cardId)
    {
        if (cardId >= 0 && cardId < cardsCollected.Length)
        {
            cardsCollected[cardId] = true;
            Debug.Log($"Carta coletada: {allCards[cardId].cardName}");
        }
    }

    public bool HasCard(int cardId)
    {
        if (cardId >= 0 && cardId < cardsCollected.Length)
        {
            return cardsCollected[cardId];
        }
        return false;
    }

    public Card GetCard(int cardId)
    {
        if (cardId >= 0 && cardId < allCards.Length)
        {
            return allCards[cardId];
        }
        return null;
    }

    public int GetCollectedCount()
    {
        int count = 0;
        foreach (bool collected in cardsCollected)
        {
            if (collected) count++;
        }
        return count;
    }
}