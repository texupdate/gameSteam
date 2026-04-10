using UnityEngine;

/// <summary>
/// Representação de um feitiço/magia
/// </summary>
[System.Serializable]
public class Spell
{
    public string spellName;
    public int manaCost;
    public int baseDamage;
    public int healAmount;
    public float range;
    public float cooldown;

    private float currentCooldown = 0;

    public bool CanCast(int currentMana)
    {
        return currentMana >= manaCost && currentCooldown <= 0;
    }

    public void Cast()
    {
        currentCooldown = cooldown;
    }

    public void Update(float deltaTime)
    {
        if (currentCooldown > 0)
        {
            currentCooldown -= deltaTime;
        }
    }
}

/// <summary>
/// Gerenciador de spells do jogador
/// </summary>
public class SpellManager : MonoBehaviour
{
    [SerializeField] private Spell[] availableSpells = new Spell[0];

    public bool CastSpell(int spellIndex, CombatUnit target)
    {
        if (spellIndex < 0 || spellIndex >= availableSpells.Length)
        {
            return false;
        }

        Spell spell = availableSpells[spellIndex];

        // TODO: Verificar mana e cooldown
        // TODO: Aplicar dano/efeito

        Debug.Log($"Feitiço {spell.spellName} lançado!");
        return true;
    }

    public Spell GetSpell(int index)
    {
        if (index >= 0 && index < availableSpells.Length)
        {
            return availableSpells[index];
        }
        return null;
    }

    public int SpellCount => availableSpells.Length;
}