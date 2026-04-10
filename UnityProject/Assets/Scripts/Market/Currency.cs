using UnityEngine;
using UnityEngine.Events;

public class Currency : MonoBehaviour
{
    public static Currency Instance { get; private set; }

    [Header("Player Currency")]
    private long playerCoins = 1000; // Starting amount

    [Header("Events")]
    public UnityEvent<long> onCoinsChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Adiciona moedas ao jogador
    /// </summary>
    public bool AddCoins(long amount)
    {
        if (amount <= 0) return false;

        playerCoins += amount;
        onCoinsChanged?.Invoke(playerCoins);
        Debug.Log($"Adicionadas {amount} moedas. Total: {playerCoins}");
        return true;
    }

    /// <summary>
    /// Remove moedas do jogador
    /// </summary>
    public bool RemoveCoins(long amount)
    {
        if (amount <= 0 || amount > playerCoins) return false;

        playerCoins -= amount;
        onCoinsChanged?.Invoke(playerCoins);
        Debug.Log($"Removidas {amount} moedas. Total: {playerCoins}");
        return true;
    }

    /// <summary>
    /// Verifica se o jogador tem moedas suficientes
    /// </summary>
    public bool HasCoins(long amount)
    {
        return playerCoins >= amount;
    }

    /// <summary>
    /// Retorna o total de moedas
    /// </summary>
    public long GetCoins()
    {
        return playerCoins;
    }

    /// <summary>
    /// Define o total de moedas (para testes/debug)
    /// </summary>
    public void SetCoins(long amount)
    {
        playerCoins = Mathf.Max(0, amount);
        onCoinsChanged?.Invoke(playerCoins);
    }
}