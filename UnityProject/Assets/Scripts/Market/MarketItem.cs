using UnityEngine;
using System;

[System.Serializable]
public class MarketItem
{
    [Header("Item Info")]
    public Card card;
    public long price;
    public string sellerId; // Player ID or NPC ID

    [Header("Listing Details")]
    public DateTime listedAt;
    public int daysUntilExpiry = 30;

    [Header("Status")]
    public bool isActive = true;
    public string buyerId = ""; // Empty if not sold yet

    public MarketItem(Card card, long price, string sellerId)
    {
        this.card = card;
        this.price = price;
        this.sellerId = sellerId;
        this.listedAt = DateTime.Now;
    }

    public bool IsExpired()
    {
        return (DateTime.Now - listedAt).TotalDays > daysUntilExpiry;
    }

    public bool IsWithinPriceRange()
    {
        // Min: 50 moedas, Max: 10.000 moedas
        return price >= 50 && price <= 10000;
    }

    public long GetTransactionFee()
    {
        // 10% taxa
        return Mathf.RoundToInt(price * 0.1f);
    }

    public long GetSellerEarnings()
    {
        return price - GetTransactionFee();
    }
}