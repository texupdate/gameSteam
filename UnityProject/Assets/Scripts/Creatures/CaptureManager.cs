using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CaptureManager : MonoBehaviour
{
    public static CaptureManager Instance { get; private set; }

    [Header("Capture Settings")]
    public float captureAttemptDuration = 3f;
    public int maxCaptureAttempts = 3;

    [Header("Current Capture")]
    public Creature currentCreature;
    public int currentVigor;
    public int captureAttempts;

    public UnityEvent<Creature> onCaptureStarted;
    public UnityEvent<bool> onCaptureAttempt;
    public UnityEvent<Card> onCaptureSuccess;
    public UnityEvent onCaptureFailed;

    private CreatureCollectionSave captureCollectionSave;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            captureCollectionSave = CreatureCollectionSaveService.Load();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Inicia o processo de captura de uma criatura
    /// </summary>
    public void StartCapture(Creature creature)
    {
        currentCreature = creature;
        currentVigor = creature.maxVigor;
        captureAttempts = 0;

        onCaptureStarted?.Invoke(creature);
        Debug.Log($"Iniciando captura de {creature.creatureName}");
    }

    /// <summary>
    /// Executa uma tentativa de captura usando uma carta
    /// </summary>
    public void AttemptCapture(Card usedCard)
    {
        if (currentCreature == null || captureAttempts >= maxCaptureAttempts)
            return;

        captureAttempts++;

        // Calculate damage based on card and nature advantages
        int damage = CalculateCaptureDamage(usedCard);
        currentVigor -= damage;

        Debug.Log($"Tentativa {captureAttempts}: Dano {damage}, Vigor restante: {currentVigor}");

        if (currentVigor <= 0)
        {
            // Capture successful
            if (captureCollectionSave == null)
                captureCollectionSave = CreatureCollectionSaveService.Load();

            var capturedId = currentCreature.GetOrCreateUniqueId();
            CreatureCollectionSaveService.MarkCaptured(ref captureCollectionSave, capturedId);
            CreatureCollectionSaveService.Save(captureCollectionSave);

            Card newCard = GenerateCardFromCreature();
            onCaptureSuccess?.Invoke(newCard);
            Debug.Log($"Captura bem-sucedida! Nova carta: {newCard.cardName}");

            // Reset
            currentCreature = null;
        }
        else if (captureAttempts >= maxCaptureAttempts)
        {
            // Capture failed
            onCaptureFailed?.Invoke();
            Debug.Log("Captura falhou - criatura escapou");

            // Reset
            currentCreature = null;
        }
        else
        {
            // Continue capture
            onCaptureAttempt?.Invoke(true);
        }
    }

    private int CalculateCaptureDamage(Card card)
    {
        int baseDamage = card.attack + card.strength;

        // Apply nature advantages
        float multiplier = NatureSystem.GetDamageMultiplier(card.naturezas, currentCreature.naturezas);

        return Mathf.RoundToInt(baseDamage * multiplier);
    }

    private Card GenerateCardFromCreature()
    {
        // Create a new card based on the creature
        Card newCard = ScriptableObject.CreateInstance<Card>();
        newCard.cardName = $"{currentCreature.creatureName} Essence";
        newCard.description = $"Carta criada da essência de {currentCreature.creatureName}";
        newCard.tier = Mathf.Min(3, currentCreature.captureDifficulty); // Max tier 3 for captured cards
        newCard.strength = currentCreature.attack / 2;
        newCard.attack = currentCreature.defense / 2;
        newCard.defense = currentCreature.defense;
        newCard.agility = Random.Range(1, 11);
        newCard.naturezas = (Natureza[])currentCreature.naturezas.Clone();
        newCard.manaCost = newCard.tier * 5;
        newCard.worldOrigin = currentCreature.worldOrigin;
        newCard.rarity = Rarity.Rare;

        // Add to collection
        CardDatabase.Instance.AddCard(newCard);

        return newCard;
    }

    /// <summary>
    /// Cancela a captura atual
    /// </summary>
    public void CancelCapture()
    {
        currentCreature = null;
        currentVigor = 0;
        captureAttempts = 0;
    }
}