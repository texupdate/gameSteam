using System.Collections.Generic;
using UnityEngine;

public class MarketDemo : MonoBehaviour
{
    [Header("Demo Settings")]
    public NPCMarket localMarket;
    public bool autoInitialize = true;

    private void Start()
    {
        if (autoInitialize)
        {
            DemonstrateMarkets();
        }
    }

    private void Update()
    {
        // Keyboard shortcuts for demo
        if (Input.GetKeyDown(KeyCode.M))
        {
            ShowLocalMarket();
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            ShowOnlineMarket();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            DemonstrateCurrencySystem();
        }
    }

    private void DemonstrateMarkets()
    {
        Debug.Log("=== DEMONSTRAÇÃO DO SISTEMA DE MARKETPLACE ===\n");

        DemonstrateCurrencySystem();
        DemonstrateLocalMarket();
        DemonstrateOnlineMarket();
    }

    private void DemonstrateCurrencySystem()
    {
        Debug.Log("--- SISTEMA DE MOEDA ---");

        if (Currency.Instance != null)
        {
            long currentCoins = Currency.Instance.GetCoins();
            Debug.Log($"Moedas do jogador: {currentCoins}");

            // Test transactions
            Currency.Instance.AddCoins(100);
            Debug.Log($"Adicionadas 100 moedas. Total: {Currency.Instance.GetCoins()}");

            Currency.Instance.RemoveCoins(50);
            Debug.Log($"Removidas 50 moedas. Total: {Currency.Instance.GetCoins()}");
        }

        Debug.Log("");
    }

    private void DemonstrateLocalMarket()
    {
        Debug.Log("--- MARKETPLACE LOCAL (NPC) ---");

        if (localMarket == null)
        {
            Debug.LogWarning("NPCMarket não configurado!");
            return;
        }

        var availableCards = localMarket.GetAvailableCards();
        Debug.Log($"Cards disponíveis no {localMarket.npcName}: {availableCards.Count}");

        if (availableCards.Count > 0)
        {
            var card = availableCards[0];
            Debug.Log($"Exemplo - Card: {card.cardName} (Tier {card.tier})");
            Debug.Log($"Stock: {localMarket.GetStock(card)}");
        }

        Debug.Log("");
    }

    private void DemonstrateOnlineMarket()
    {
        Debug.Log("--- MARKETPLACE ONLINE (PLAYER-TO-PLAYER) ---");

        if (OnlineMarketManager.Instance == null)
        {
            Debug.LogWarning("OnlineMarketManager não configurado!");
            return;
        }

        var listings = OnlineMarketManager.Instance.GetAllListings();
        Debug.Log($"Itens listados no marketplace: {listings.Count}");

        if (listings.Count > 0)
        {
            var item = listings[0];
            Debug.Log($"Exemplo - Card: {item.card.cardName}, Preço: {item.price} moedas");
            Debug.Log($"Taxa de transação (10%): {item.GetTransactionFee()} moedas");
            Debug.Log($"Ganho do vendedor: {item.GetSellerEarnings()} moedas");
        }

        Debug.Log($"Reputação do jogador: {OnlineMarketManager.Instance.GetPlayerReputation("self")} ⭐");

        Debug.Log("");
    }

    private void ShowLocalMarket()
    {
        Debug.Log("=== ABRINDO MARKETPLACE LOCAL ===");
        DemonstrateLocalMarket();
    }

    private void ShowOnlineMarket()
    {
        Debug.Log("=== ABRINDO MARKETPLACE ONLINE ===");
        DemonstrateOnlineMarket();
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 400, 20), "=== DEMONSTRAÇÃO DO SISTEMA DE MARKETPLACE ===");
        GUI.Label(new Rect(10, 30, 400, 20), "Pressione M: Mostrar Marketplace Local");
        GUI.Label(new Rect(10, 50, 400, 20), "Pressione O: Mostrar Marketplace Online");
        GUI.Label(new Rect(10, 70, 400, 20), "Pressione C: Demonstrar Sistema de Moeda");

        if (Currency.Instance != null)
        {
            GUI.Label(new Rect(10, 100, 400, 20), $"Moedas: {Currency.Instance.GetCoins()}");
        }

        if (localMarket != null)
        {
            GUI.Label(new Rect(10, 120, 400, 20), $"NPC Market: {localMarket.npcName}");
            GUI.Label(new Rect(10, 140, 400, 20), $"Cards Disponíveis: {localMarket.GetAvailableCards().Count}");
        }

        if (OnlineMarketManager.Instance != null)
        {
            GUI.Label(new Rect(10, 160, 400, 20), $"Online Market Listings: {OnlineMarketManager.Instance.GetAllListings().Count}");
        }
    }
}