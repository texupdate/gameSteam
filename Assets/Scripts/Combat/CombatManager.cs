using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Gerenciador de combate turn-based
/// </summary>
public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance { get; private set; }

    [SerializeField] private bool isSimulated = false; // Para testes

    private CombatUnit playerUnit;
    private CombatUnit enemyUnit;
    private List<CombatUnit> turnOrder = new List<CombatUnit>();
    private int currentTurnIndex = 0;
    private bool combatActive = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void StartBattle(CombatUnit player, CombatUnit enemy)
    {
        playerUnit = player;
        enemyUnit = enemy;
        combatActive = true;

        // Estabelecer ordem de turnos baseado em agilidade
        DetermineTurnOrder();

        Debug.Log("Combate iniciado!");
        EventManager.Instance?.TriggerCombatStarted(playerUnit, enemyUnit);
    }

    private void DetermineTurnOrder()
    {
        turnOrder.Clear();

        if (playerUnit.Agility >= enemyUnit.Agility)
        {
            turnOrder.Add(playerUnit);
            turnOrder.Add(enemyUnit);
        }
        else
        {
            turnOrder.Add(enemyUnit);
            turnOrder.Add(playerUnit);
        }

        currentTurnIndex = 0;
    }

    public void ExecutePlayerAction(CombatAction action)
    {
        if (!combatActive || GetCurrentUnit() != playerUnit)
        {
            Debug.Log("Não é o turno do jogador!");
            return;
        }

        // Executar ação
        switch (action.actionType)
        {
            case CombatActionType.Attack:
                playerUnit.TakeDamage(enemyUnit.GetDamage());
                break;
            case CombatActionType.Spell:
                // TODO: Implementar lançamento de feitiço
                break;
            case CombatActionType.Defend:
                // TODO: Implementar defesa
                break;
            case CombatActionType.Item:
                // TODO: Implementar uso de item
                break;
        }

        NextTurn();
    }

    private void NextTurn()
    {
        currentTurnIndex++;
        if (currentTurnIndex >= turnOrder.Count)
        {
            currentTurnIndex = 0;
        }

        // Verificar se combate terminou
        if (!playerUnit.IsAlive || !enemyUnit.IsAlive)
        {
            EndBattle();
        }
    }

    private void EndBattle()
    {
        combatActive = false;
        Debug.Log("Combate terminou!");
        EventManager.Instance?.TriggerCombatEnded(playerUnit, enemyUnit);
        GameManager.Instance.EndCombat();
    }

    public CombatUnit GetCurrentUnit()
    {
        return turnOrder[currentTurnIndex];
    }

    public bool IsPlayerTurn()
    {
        return combatActive && GetCurrentUnit() == playerUnit;
    }

    public bool CombatActive => combatActive;
}

/// <summary>
/// Representa uma ação em combate
/// </summary>
[System.Serializable]
public struct CombatAction
{
    public CombatActionType actionType;
    public int targetIndex;
    public int value; // Para spells: índice do feitiço, para defesa: nível de defesa, etc
}

public enum CombatActionType
{
    Attack,
    Spell,
    Defend,
    Item,
    Escape
}