using UnityEngine;

public class CardDemo : MonoBehaviour
{
    [Header("Demo Cards")]
    public Card demoCard1;
    public Card demoCard2;

    [Header("Demo Enemies")]
    public GameObject enemy1;
    public GameObject enemy2;

    private void Start()
    {
        // Demonstra o sistema de naturezas
        DemonstrateNatureSystem();

        // Demonstra progressão
        DemonstrateProgression();

        // Demonstra combate com cartas
        DemonstrateCardCombat();
    }

    private void DemonstrateNatureSystem()
    {
        Debug.Log("=== SISTEMA DE NATUREZAS ===");

        if (demoCard1 != null && demoCard2 != null)
        {
            float multiplier = NatureSystem.GetDamageMultiplier(demoCard1.naturezas, demoCard2.naturezas);
            Debug.Log($"{demoCard1.cardName} vs {demoCard2.cardName}: Multiplicador = {multiplier}x");

            string combination = NatureSystem.GetCombinationEffect(
                demoCard1.naturezas[0],
                demoCard1.naturezas.Length > 1 ? demoCard1.naturezas[1] : demoCard1.naturezas[0]
            );
            Debug.Log($"Combinação de {demoCard1.cardName}: {combination}");
        }
    }

    private void DemonstrateProgression()
    {
        Debug.Log("=== SISTEMA DE PROGRESSÃO ===");

        var progression = ProgressionManager.Instance;
        Debug.Log($"Level atual: {progression.playerLevel}");
        Debug.Log($"Tier atual: {progression.currentTier}");
        Debug.Log($"Experiência: {progression.experience}/{progression.GetExperienceForNextLevel()}");
        Debug.Log($"Progresso para próximo level: {progression.GetLevelProgress() * 100f}%");

        // Simula ganho de experiência
        progression.AddExperience(50);
    }

    private void DemonstrateCardCombat()
    {
        Debug.Log("=== SISTEMA DE COMBATE ===");

        var deckManager = DeckManager.Instance;
        var cardDatabase = CardDatabase.Instance;

        if (cardDatabase != null)
        {
            var availableCards = cardDatabase.GetAvailableCards();
            Debug.Log($"Cartas disponíveis para o tier atual: {availableCards.Count}");

            // Demonstra deck stats
            var deckStats = deckManager.GetDeckStats();
            Debug.Log($"Poder total do deck: {deckStats.totalStrength + deckStats.totalAttack + deckStats.totalDefense + deckStats.totalAgility}");
            Debug.Log($"Tier médio do deck: {deckStats.averageTier}");
        }
    }

    private void Update()
    {
        // Demonstrações por input
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            // Adiciona experiência
            ProgressionManager.Instance.AddExperience(25);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            // Tenta adicionar carta ao deck
            if (demoCard1 != null)
            {
                bool success = DeckManager.Instance.AddCardToEquipped(demoCard1);
                Debug.Log($"Adicionou {demoCard1.cardName} ao deck: {success}");
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            // Mostra stats do deck
            var stats = DeckManager.Instance.GetDeckStats();
            Debug.Log($"Deck Stats - Ataque: {stats.totalAttack}, Defesa: {stats.totalDefense}");
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            // Demonstra sistema de captura
            DemonstrateCaptureSystem();
        }
    }

    private void DemonstrateCaptureSystem()
    {
        Debug.Log("=== SISTEMA DE CAPTURA DE CRIATURAS ===");

        var creatureDB = CreatureDatabase.Instance;
        if (creatureDB != null)
        {
            var medievalCreatures = creatureDB.GetCreaturesForWorld(WorldType.Medieval);
            Debug.Log($"Criaturas medievais disponíveis: {medievalCreatures.Count}");

            if (medievalCreatures.Count > 0)
            {
                var dragon = medievalCreatures.Find(c => c.creatureName.Contains("Dragão"));
                if (dragon != null)
                {
                    Debug.Log($"Exemplo - {dragon.creatureName}: Vigor {dragon.maxVigor}, Naturezas: {string.Join(", ", dragon.naturezas)}");

                    // Simular taxa de captura
                    float successRate = dragon.GetCaptureSuccessRate(ProgressionManager.Instance.playerLevel, new Natureza[] { Natureza.Fogo });
                    Debug.Log($"Taxa de captura com Fogo: {successRate * 100f}%");
                }
            }
        }
    }

    private void OnGUI()
    {
        // Interface simples para demonstração
        GUI.Label(new Rect(10, 10, 300, 20), "=== DEMONSTRAÇÃO DO SISTEMA DE CARTAS ===");
        GUI.Label(new Rect(10, 30, 300, 20), "Pressione 1: Ganhar EXP");
        GUI.Label(new Rect(10, 50, 300, 20), "Pressione 2: Adicionar carta ao deck");
        GUI.Label(new Rect(10, 70, 300, 20), "Pressione 3: Ver stats do deck");
        GUI.Label(new Rect(10, 90, 300, 20), "Pressione 4: Demonstrar captura");

        // Mostra informações atuais
        var progression = ProgressionManager.Instance;
        GUI.Label(new Rect(10, 100, 300, 20), $"Level: {progression.playerLevel} | Tier: {progression.currentTier}");
        GUI.Label(new Rect(10, 120, 300, 20), $"EXP: {progression.experience}/{progression.GetExperienceForNextLevel()}");

        var deck = DeckManager.Instance;
        GUI.Label(new Rect(10, 150, 300, 20), $"Cartas equipadas: {deck.equippedCards.Count}/{deck.maxEquippedCards}");
        GUI.Label(new Rect(10, 170, 300, 20), $"Cartas ativas: {deck.activeCards.Count}/{deck.maxActiveCards}");
    }
}