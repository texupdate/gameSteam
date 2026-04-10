# 🌮 Sistema de Captura de Criaturas - Soul Dust

## 📖 Visão Geral

O **Sistema de Captura de Criaturas** é uma nova mecânica integrada a Soul Dust que permite ao jogador capturar e transformar criaturas místicas em Cartas de Alma.

## 🧬 Lore: Essência Mágica

Existem três tipos de pessoas em relação à magia:

1. **Pessoas Comuns**: Veem apenas o jogo de cartas como entretenimento
2. **Despertos de Magia**: Percebem a verdadeira essência mágica dentro das cartas
3. **O Jogador**: Após o despertar, descobre que criaturas vivas também carregam essências mágicas que podem ser capturadas e transformadas em cartas

## ⚙️ Mecânica de Captura

### Fase 1: Encontro com Criatura

- Ao explorar áreas selvagens, há chance de encontrar criaturas
- Base: 5% de chance a cada intervalo de tempo
- Taxa modificada por:
  - Mundo (Medieval: 1.2x, Moderno: 0.8x)
  - Área específica (Florestas: 1.5x, Laboratórios: 1.4x)
  - Tempo/Condições

### Fase 2: Combate de Captura (Turn-Based)

```
1. Criatura aparece com seu Vigor máximo
2. Jogador usa cartas para atacar a criatura
3. Cada ataque reduz o Vigor
4. Dano é modificado por:
   - Atributos da carta usada
   - Vantagens de natureza (+15% buff)
   - Desvantagens de natureza (-15% debuff)
5. Criatura contra-ataca com dano reduzido
6. Combate termina quando:
   - Vigor da criatura = 0 → CAPTURA BEM-SUCEDIDA
   - Tentativas maximas (3) atingidas → CAPTURA FALHA
   - Jogador desiste → CAPTURA CANCELADA
```

### Fase 3: Geração de Carta

Quando a criatura é capturada:

1. **Nova Carta é Criada** baseada na criatura:
   - Nome: `"[Nome da Criatura] Essence"`
   - Tier: Min(3, Dificuldade da Criatura)
   - Atributos: Derivados da criatura
   - Naturezas: Herdadas da criatura
   - Raridade: Rara

2. **Adicionada ao Deck** e Inventário

3. **EXP Bônus**: Jogador recebe experiência pela captura bem-sucedida

## 📊 Criaturas por Mundo

### Medieval

| Nome | Vigor | Atributos | Naturezas | Dificuldade | Habitat |
|------|-------|-----------|-----------|-------------|---------|
| Dragão Menor | 50 | ATK 15, DEF 12 | Fogo, Aéreo | 3 | Montanhas |
| Fada da Floresta | 30 | ATK 8, DEF 6 | Arcano, Luz | 2 | Floresta Encantada |
| Gólem | 60 | ATK 12, DEF 18 | Terrestre, Metal | 3 | Ruínas |

### Moderno

| Nome | Vigor | Atributos | Naturezas | Dificuldade | Habitat |
|------|-------|-----------|-----------|-------------|---------|
| Ciborgue Selvagem | 45 | ATK 12, DEF 18 | Mecânico, Elétrico | 3 | Favela Digital |
| Mutante Digital | 35 | ATK 10, DEF 10 | Tóxico, Psíquico | 2 | Laboratórios |

### Futurista

| Nome | Vigor | Atributos | Naturezas | Dificuldade | Habitat |
|------|-------|-----------|-----------|-------------|---------|
| Entidade Digital | 40 | ATK 10, DEF 8 | Elétrico, Psíquico | 4 | Rede Neural |
| Constructo Quântico | 55 | ATK 14, DEF 14 | Arcano, Rádio | 4 | Câmara Quântica |

## 🎯 Taxa de Sucesso de Captura

```
Taxa Base = 30% + (2% × Level do Jogador)
Taxa Com Vantagem = +10% para cada natureza do jogador vantajosa
Taxa Com Dificuldade = -5% por nível de dificuldade acima de 1

Fórmula Final: Clamp(baseRate, 10%, 90%)
```

**Exemplo**:
- Nível do Jogador: 20 (base = 30% + 40% = 70%)
- Natureza com Vantagem: Fogo vence Dragão Medieval (+10%)
- Dificuldade do Dragão: 3 (-10%)
- **Taxa Final: 70% + 10% - 10% = 70%**

## 📝 Scripts Implementados

### `Creature.cs` (ScriptableObject)
```csharp
- creatureName: Nome da criatura
- description: Descrição visual/narrativa
- worldOrigin: Mundo onde pode ser encontrada
- maxVigor: Vida da criatura
- attack/defense: Atributos
- naturezas: Tipos elementais (até 2)
- captureDifficulty: 1-5
- encounterRate: Probabilidade de aparição
- habitats: Locais onde pode aparecer
- GetCaptureSuccessRate(): Calcula % de sucesso
```

### `CaptureManager.cs` (Singleton)
```csharp
- StartCapture(creature): Inicia combate de captura
- AttemptCapture(card): Tenta capturar usando uma carta
- CalculateCaptureDamage(card): Calcula dano com vantagens
- GenerateCardFromCreature(): Cria nova carta
- CancelCapture(): Desiste da captura
```

### `CreatureDatabase.cs` (Singleton)
```csharp
- GetCreaturesForWorld(worldType): Retorna criaturas de um mundo
- GetRandomCreatureForArea(areaName): Retorna criatura aleatória
- medievalCreatures/modernCreatures/futuristicCreatures: Listas filtradas
```

### `CreatureEncounter.cs` (MonoBehaviour)
```csharp
- SetCurrentArea(areaName, worldType): Define área atual
- CheckForEncounter(): Verifica possibilidade de encontro
- TriggerEncounter(): Inicia encontro
- GetWorldModifier(): Modifica taxa por mundo
- GetAreaModifier(): Modifica taxa por área
```

## 🎮 Sistema de Bloqueios

### Progressão Desoravada

A captura é **desbloqueada após o Ato 1**, quando o jogador:
- Completa o tutorial básico
- Encontra sua primeira Carta-Runa
- Aprende a canalizar energia mágica
- **Interação**: NPC "Mystica" (Medieval) ensina sobre essências

## 🚀 Integração com Sistemas Existentes

### 1. Progressão
- Captura bem-sucedida = EXP bônus
- Tiering da carta gerada baseado em dificuldade

### 2. Sistema de Naturezas
- Vantagens aplicadas no combate de captura
- Buffs/debuffs de combinações funcionam igual

### 3. Deck Management
- Cartas capturadas adicionadas ao CardDatabase
- Podem ser incluídas no deck como qualquer outra carta

### 4. Exploração
- Encontros apenas em áreas selvagens definidas
- Modificadores por bioma/localização

## 📊 Balanceamento

### Chance de Encontro por Tempo
```
- Florestas de dia: 1.2x
- Florestas à noite: 1.6x
- Laboratórios: 1.4x
- Cidades: 0.3x
```

### Dano no Combate de Captura
- Dano mínimo: 1
- Dano máximo: 50 (com todos os bônus)
- Criatura contra-ataca com 50% do dano

### Taxa de Sucesso para Captura
- Mínimo: 10% (garantido pelo menos uma chance)
- Máximo: 90% (nunca 100% garantido)
- Recomendado: 50-70% para balanceamento

## 🎬 Fluxo de Captura Completo

```
1. Jogador explora → Encontro Aleatório Disparado
2. Tela de Captura aparece com criatura
3. Jogador seleciona carta para atacar
4. Dano calculado → Vigor reduz
5. Criatura contra-ataca (se vigor > 0)
6. Um de três cenários:
   a. Vigor = 0 → Captura bem-sucedida! Carta criada
   b. Tentativas = 3 → Captura falhou, criatura escapa
   c. Jogador cancela → Retorna ao mapa
7. Volta à exploração
```

## 🐛 Debug & Testes

### Comandos de Teste (CardDemo.cs)
```
Pressione 4: Demonstrar sistema de captura
- Mostra criaturas medievais disponíveis
- Calcula taxa de sucesso para exemplo
- Logs de verificação
```

### Console Logs
```
"Encontrou uma criatura: [Nome]!"
"Iniciando captura de [Nome]"
"Tentativa X: Dano Y, Vigor restante: Z"
"Captura bem-sucedida! Nova carta: [Nome]"
"Captura falhou - criatura escapou"
```

---

**Versão**: 1.0
**Data**: Abril 2026
**Status**: Prototipado e Pronto para Testes
