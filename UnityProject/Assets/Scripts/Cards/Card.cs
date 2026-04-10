using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Soul Dust/Card")]
public class Card : ScriptableObject
{
    [Header("Basic Info")]
    public string cardName;
    public string description;
    public Sprite artwork;
    public int tier; // 1-5, unlocked by player level

    [Header("Attributes")]
    public int strength; // Força
    public int attack;   // Ataque
    public int defense;  // Defesa
    public int agility;  // Agilidade

    [Header("Naturezas")]
    public Natureza[] naturezas; // Up to 2 elemental types

    [Header("Combat")]
    public int manaCost;
    public string specialEffect;
    public CardEffectType effectType;

    [Header("Collection")]
    public Rarity rarity;
    public WorldType worldOrigin;
    public bool isCollected = false;

    // Calculated properties
    public int TotalPower => strength + attack + defense + agility;
    public bool IsUnlocked(int playerLevel) => GetRequiredLevel() <= playerLevel;

    private int GetRequiredLevel()
    {
        return tier switch
        {
            1 => 1,
            2 => 11,
            3 => 21,
            4 => 31,
            5 => 41,
            _ => 1
        };
    }
}

public enum Natureza
{
    Fogo, Agua, Gelo, Metal, Biologico, Sombrio,
    Luz, Arcano, Terrestre, Aereo, Eletrico, Veneno,
    Psiquico, Radio, Toxico, Divino, Mecanico, Fantasma
}

public enum CardEffectType
{
    Damage, Heal, Buff, Debuff, Special
}

public enum Rarity
{
    Common, Rare, Legendary, Special
}

public enum WorldType
{
    Medieval, Modern, Futuristic
}