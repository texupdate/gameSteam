using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CardCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    public float turnDuration = 2f;
    public int maxManaPerTurn = 10;

    [Header("Current Combat State")]
    public bool isPlayerTurn = true;
    public int currentMana;
    public List<Card> availableCards = new List<Card>();

    public UnityEvent<Card> onCardPlayed;
    public UnityEvent onTurnEnd;
    public UnityEvent onCombatEnd;

    private void Start()
    {
        InitializeCombat();
    }

    /// <summary>
    /// Inicializa o combate com as cartas ativas do jogador
    /// </summary>
    public void InitializeCombat()
    {
        currentMana = maxManaPerTurn;
        availableCards = new List<Card>(DeckManager.Instance.activeCards);
        isPlayerTurn = true;
    }

    /// <summary>
    /// Tenta usar uma carta em combate
    /// </summary>
    public bool PlayCard(Card card, GameObject target = null)
    {
        if (!isPlayerTurn)
        {
            Debug.LogWarning("Não é o turno do jogador!");
            return false;
        }

        if (!availableCards.Contains(card))
        {
            Debug.LogWarning("Carta não disponível!");
            return false;
        }

        if (currentMana < card.manaCost)
        {
            Debug.LogWarning("Mana insuficiente!");
            return false;
        }

        // Consome mana
        currentMana -= card.manaCost;

        // Executa o efeito da carta
        ExecuteCardEffect(card, target);

        // Remove carta da lista disponível (até o fim do combate)
        availableCards.Remove(card);

        onCardPlayed?.Invoke(card);

        // Verifica se deve terminar o turno
        if (availableCards.Count == 0 || currentMana <= 0)
        {
            StartCoroutine(EndPlayerTurn());
        }

        return true;
    }

    /// <summary>
    /// Executa o efeito de uma carta
    /// </summary>
    private void ExecuteCardEffect(Card card, GameObject target)
    {
        switch (card.effectType)
        {
            case CardEffectType.Damage:
                ExecuteDamage(card, target);
                break;
            case CardEffectType.Heal:
                ExecuteHeal(card);
                break;
            case CardEffectType.Buff:
                ExecuteBuff(card);
                break;
            case CardEffectType.Debuff:
                ExecuteDebuff(card, target);
                break;
            case CardEffectType.Special:
                ExecuteSpecial(card, target);
                break;
        }
    }

    private void ExecuteDamage(Card card, GameObject target)
    {
        if (target == null) return;

        // Calcula dano base
        float baseDamage = card.attack * 1.5f;

        // Aplica multiplicadores de natureza se houver target com naturezas
        EnemyAI enemyAI = target.GetComponent<EnemyAI>();
        if (enemyAI != null && enemyAI.enemyNaturezas.Length > 0)
        {
            float natureMultiplier = NatureSystem.GetDamageMultiplier(card.naturezas, enemyAI.enemyNaturezas);
            baseDamage *= natureMultiplier;
        }

        // Aplica dano
        // enemyAI.TakeDamage(Mathf.RoundToInt(baseDamage));

        Debug.Log($"Carta {card.cardName} causou {baseDamage} de dano!");
    }

    private void ExecuteHeal(Card card)
    {
        // Cura o jogador
        int healAmount = card.strength * 2;
        // PlayerController.Instance.Heal(healAmount);

        Debug.Log($"Carta {card.cardName} curou {healAmount} HP!");
    }

    private void ExecuteBuff(Card card)
    {
        // Aplica buff ao jogador baseado na natureza
        foreach (var natureza in card.naturezas)
        {
            switch (natureza)
            {
                case Natureza.Fogo:
                    // +20% ataque por 3 turnos
                    break;
                case Natureza.Metal:
                    // +30% defesa por 2 turnos
                    break;
                // Adicione mais buffs conforme necessário
            }
        }

        Debug.Log($"Carta {card.cardName} aplicou buff!");
    }

    private void ExecuteDebuff(Card card, GameObject target)
    {
        if (target == null) return;

        // Aplica debuff ao inimigo baseado na natureza
        foreach (var natureza in card.naturezas)
        {
            switch (natureza)
            {
                case Natureza.Veneno:
                    // Dano por veneno por 3 turnos
                    break;
                case Natureza.Gelo:
                    // Reduz agilidade
                    break;
                // Adicione mais debuffs conforme necessário
            }
        }

        Debug.Log($"Carta {card.cardName} aplicou debuff!");
    }

    private void ExecuteSpecial(Card card, GameObject target)
    {
        // Efeitos especiais únicos
        string effect = NatureSystem.GetCombinationEffect(
            card.naturezas.Length > 0 ? card.naturezas[0] : Natureza.Fogo,
            card.naturezas.Length > 1 ? card.naturezas[1] : Natureza.Fogo
        );

        Debug.Log($"Carta {card.cardName} ativou efeito especial: {effect}");
    }

    /// <summary>
    /// Termina o turno do jogador
    /// </summary>
    private IEnumerator EndPlayerTurn()
    {
        isPlayerTurn = false;
        onTurnEnd?.Invoke();

        yield return new WaitForSeconds(turnDuration);

        // Turno do inimigo
        StartCoroutine(ExecuteEnemyTurn());
    }

    /// <summary>
    /// Executa o turno do inimigo
    /// </summary>
    private IEnumerator ExecuteEnemyTurn()
    {
        // Lógica simples do inimigo - você pode expandir isso
        Debug.Log("Inimigo executando turno...");

        yield return new WaitForSeconds(turnDuration);

        // Volta para o turno do jogador
        isPlayerTurn = true;
        currentMana = maxManaPerTurn;
        availableCards = new List<Card>(DeckManager.Instance.activeCards);

        onTurnEnd?.Invoke();
    }

    /// <summary>
    /// Permite ao jogador trocar uma carta ativa por uma da reserva
    /// </summary>
    public bool SwapCard(Card activeCard, Card reserveCard)
    {
        return DeckManager.Instance.SwapActiveCard(activeCard, reserveCard);
    }

    /// <summary>
    /// Calcula a iniciativa baseada na agilidade das cartas
    /// </summary>
    public int CalculateInitiative(Card card)
    {
        return card.agility + Random.Range(0, 10);
    }
}