using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Gerenciador de eventos globais do jogo
/// Implementa o padrão Observer para comunicação entre sistemas
/// </summary>
public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; private set; }

    // Eventos do jogador
    public delegate void PlayerEvent(GameObject player);
    public event PlayerEvent OnPlayerSpawned;
    public event PlayerEvent OnPlayerDied;
    public event PlayerEvent OnPlayerMovedToNewTile;

    // Eventos de combate
    public delegate void CombatEvent(CombatUnit attacker, CombatUnit defender);
    public event CombatEvent OnCombatStarted;
    public event CombatEvent OnCombatEnded;

    // Eventos de runas
    public delegate void RunaDiscoveredEvent(int runaIndex);
    public event RunaDiscoveredEvent OnRunaDiscovered;
    public event RunaDiscoveredEvent OnRunaActivated;

    // Eventos de mundo
    public delegate void WorldTransitionEvent(Constants.WorldType newWorld);
    public event WorldTransitionEvent OnWorldChanged;

    // Eventos de save
    public delegate void SaveEvent(string saveFile);
    public event SaveEvent OnGameSaved;
    public event SaveEvent OnGameLoaded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void TriggerPlayerSpawned(GameObject player) => OnPlayerSpawned?.Invoke(player);
    public void TriggerPlayerDied(GameObject player) => OnPlayerDied?.Invoke(player);
    public void TriggerPlayerMovedToNewTile(GameObject player) => OnPlayerMovedToNewTile?.Invoke(player);

    public void TriggerCombatStarted(CombatUnit attacker, CombatUnit defender) => OnCombatStarted?.Invoke(attacker, defender);
    public void TriggerCombatEnded(CombatUnit attacker, CombatUnit defender) => OnCombatEnded?.Invoke(attacker, defender);

    public void TriggerRunaDiscovered(int runaIndex) => OnRunaDiscovered?.Invoke(runaIndex);
    public void TriggerRunaActivated(int runaIndex) => OnRunaActivated?.Invoke(runaIndex);

    public void TriggerWorldChanged(Constants.WorldType newWorld) => OnWorldChanged?.Invoke(newWorld);

    public void TriggerGameSaved(string saveFile) => OnGameSaved?.Invoke(saveFile);
    public void TriggerGameLoaded(string saveFile) => OnGameLoaded?.Invoke(saveFile);
}