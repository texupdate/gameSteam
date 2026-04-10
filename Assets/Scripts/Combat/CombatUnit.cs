using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Unidade de combate genérica (Jogador ou Inimigo)
/// </summary>
public class CombatUnit : MonoBehaviour
{
    [SerializeField] protected string unitName = "Unit";
    [SerializeField] protected int maxHealth = 100;
    [SerializeField] protected int attack = 10;
    [SerializeField] protected int defense = 5;
    [SerializeField] protected int agility = 8;

    protected int currentHealth;
    protected int currentMana = 50;
    protected int maxMana = 50;
    protected bool isAlive = true;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }

    public virtual void TakeDamage(int damage)
    {
        int actualDamage = Mathf.Max(1, damage - (defense / 2));
        currentHealth -= actualDamage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            isAlive = false;
            OnDeath();
        }
    }

    public virtual void Heal(int amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    public virtual int GetDamage()
    {
        return attack + Random.Range(-2, 3); // Aleatoriedade simples
    }

    public virtual void OnDeath()
    {
        Debug.Log($"{unitName} morreu!");
        Destroy(gameObject);
    }

    public bool IsAlive => isAlive && currentHealth > 0;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public int Agility => agility;
    public string UnitName => unitName;
}