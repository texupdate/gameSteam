using System.Collections.Generic;
using UnityEngine;

public static class NatureSystem
{
    // Matriz de vantagens: chave = natureza atacante, valor = naturezas que ela vence
    private static readonly Dictionary<Natureza, Natureza[]> advantages = new()
    {
        { Natureza.Fogo, new[] { Natureza.Biologico, Natureza.Gelo } },
        { Natureza.Agua, new[] { Natureza.Fogo, Natureza.Terrestre } },
        { Natureza.Gelo, new[] { Natureza.Agua, Natureza.Aereo } },
        { Natureza.Metal, new[] { Natureza.Biologico, Natureza.Toxico } },
        { Natureza.Biologico, new[] { Natureza.Eletrico, Natureza.Mecanico } },
        { Natureza.Sombrio, new[] { Natureza.Luz, Natureza.Psiquico } },
        { Natureza.Luz, new[] { Natureza.Sombrio, Natureza.Fantasma } },
        { Natureza.Arcano, new[] { Natureza.Mecanico, Natureza.Divino } },
        { Natureza.Terrestre, new[] { Natureza.Aereo, Natureza.Eletrico } },
        { Natureza.Aereo, new[] { Natureza.Terrestre, Natureza.Metal } },
        { Natureza.Eletrico, new[] { Natureza.Agua, Natureza.Mecanico } },
        { Natureza.Veneno, new[] { Natureza.Biologico, Natureza.Psiquico } },
        { Natureza.Psiquico, new[] { Natureza.Sombrio, Natureza.Fantasma } },
        { Natureza.Radio, new[] { Natureza.Mecanico, Natureza.Toxico } },
        { Natureza.Toxico, new[] { Natureza.Biologico, Natureza.Divino } },
        { Natureza.Divino, new[] { Natureza.Sombrio, Natureza.Arcano } },
        { Natureza.Mecanico, new[] { Natureza.Biologico, Natureza.Aereo } },
        { Natureza.Fantasma, new[] { Natureza.Psiquico, Natureza.Divino } }
    };

    /// <summary>
    /// Calcula o multiplicador de dano baseado nas naturezas
    /// </summary>
    public static float GetDamageMultiplier(Natureza[] attackerNatures, Natureza[] defenderNatures)
    {
        float multiplier = 1.0f;

        foreach (var attackNature in attackerNatures)
        {
            foreach (var defendNature in defenderNatures)
            {
                if (advantages.TryGetValue(attackNature, out var weakNatures))
                {
                    if (System.Array.Exists(weakNatures, n => n == defendNature))
                    {
                        multiplier += 0.15f; // +15% vantagem
                    }
                }
            }
        }

        return multiplier;
    }

    /// <summary>
    /// Verifica se uma natureza tem vantagem sobre outra
    /// </summary>
    public static bool HasAdvantage(Natureza attacker, Natureza defender)
    {
        return advantages.TryGetValue(attacker, out var weakNatures) &&
               System.Array.Exists(weakNatures, n => n == defender);
    }

    /// <summary>
    /// Retorna todas as naturezas que uma natureza específica vence
    /// </summary>
    public static Natureza[] GetAdvantages(Natureza nature)
    {
        return advantages.TryGetValue(nature, out var weakNatures) ? weakNatures : new Natureza[0];
    }

    /// <summary>
    /// Calcula bônus de combinação especial para duas naturezas
    /// </summary>
    public static string GetCombinationEffect(Natureza nature1, Natureza nature2)
    {
        // Combinações especiais do draft
        if ((nature1 == Natureza.Fogo && nature2 == Natureza.Metal) ||
            (nature1 == Natureza.Metal && nature2 == Natureza.Fogo))
        {
            return "Dragão Forjado - Buff duplo em ataque";
        }

        if ((nature1 == Natureza.Arcano && nature2 == Natureza.Psiquico) ||
            (nature1 == Natureza.Psiquico && nature2 == Natureza.Arcano))
        {
            return "Mente Ancestral - Controle mental";
        }

        if ((nature1 == Natureza.Eletrico && nature2 == Natureza.Mecanico) ||
            (nature1 == Natureza.Mecanico && nature2 == Natureza.Eletrico))
        {
            return "Ciborgue - Regeneração automática";
        }

        return "Combinação básica";
    }
}