# 📖 Game Design Document (GDD)
## Soul Dust - The Multidimensional Card RPG

## 0. 📌 SUMÁRIO
- [1. Visão Geral do Jogo](#1-visão-geral-do-jogo)
- [2. História e Narrativa](#2-história-e-narrativa)
- [3. Mecânicas de Jogo](#3-%EF%B8%8F-mecânicas-de-jogo)
- [4. Design dos Mundos](#4-%F0%9F%8C%8D-design-dos-mundos)
- [5. Objetivos e Progressão](#5-%F0%9F%8E%AF-objetivos-e-progressão)
- [6. Estrutura de Dados](#6-%F0%9F%92%BE-estrutura-de-dados)
- [7. Estrutura do Projeto Unity](#7-%F0%9F%93%8B-estrutura-do-projeto-unity)
- [8. Cronograma de Desenvolvimento](#8-%E2%9A%92%EF%B8%8F-cronograma-de-desenvolvimento)
- [9. Sistema de Naturezas Detalhado](#9-%F0%9F%8E%A8-sistema-de-naturezas-detalhado)
- [10. Notas de Desenvolvimento](#10-%E2%9C%8F%EF%B8%8F-notas-de-desenvolvimento)
- [11. Glossário](#11-%F0%9F%93%98-glossário)
- [12. Planejamento Essencial](#12-%F0%9F%8E%AD-planejamento-essencial)

---

## 1. 🎮 VISÃO GERAL DO JOGO

### Conceito Principal
**Soul Dust** é um RPG isométrico 2D de exploração onde o jogador viaja por três civilizações distintas conectadas por portais mágicos. O jogador coleta e evolui **Cartas-Runa** - essências mágicas que funcionam como habilidades especiais - para dominar o destino dos mundos.

### Tagline
*"Colete almas, domine o destino, controle os mundos."*

### Gênero
- RPG de Exploração Isométrica
- Soul Card Collection System
- Turn-based Combat
- Mundo Aberto (3 regiões temáticas com essências únicas)

### Plataforma Alvo
- **Engine**: Unity 2023 LTS
- **Plataforma**: PC (Windows/Mac/Linux)
- **Resolução**: 1920x1080 (ajustável)

### Público-Alvo
- Jogadores de 16+ anos
- Fãs de RPG clássicos + Card Games
- Apreciadores de narrativas complexas
- Jogadores casuais e hardcore

---

## 2. 📚 HISTÓRIA E NARRATIVA

### Premissa Geral
Há séculos, as três civilizações existiam em harmonia através de uma fonte de energia mágica comum. Um cataclismo fragmentou o mundo em três regiões isoladas, mas uma conexão mística permanece: as **Cartas-Runa** - artefatos que contêm essência mágica ancestral.

O jogador é um **Duelista Dimensional** que descobre a capacidade de canalizar essas cartas para abrir portais e acessar poderes além da imaginação.

**O Jogo das Cartas**: Em todas as três civilizações, existe um popular jogo de cartas estratégico que serve como entretenimento comum. No entanto, apenas os "Despertos de Magia" - indivíduos com sensibilidade especial - conseguem perceber a verdadeira essência de poder que flui nas cartas.

**Mistério dos Portais**: Cada mundo parece isolado após o cataclisma, mas portais ocultos conectam os três universos. Esse colapso é um mistério no começo do jogo e só começa a se revelar no meio/final da história de cada mundo.

**Objetivo do Mundo**: O foco principal em cada região é capturar a Soul Dust das criaturas para acessar as Runas. A medida que o jogador avança, ele descobre o verdadeiro plano da força suprema que causou o cataclisma.

### Trama Principal

**Ato 1 - O Despertar**
- Jogador encontra sua primeira Carta-Runa
- Aprende a canalizar energia mágica básica
- Descobre que as cartas escondem runas ancestrais

**Ato 2 - A Jornada**
- Explora os 3 mundos coletando cartas
- Evolui seu poder através de desafios
- Desbloqueia tiers mais altos de cartas
- Enfrenta guardiões e duelistas rivais

**Ato 3 - A Revelação**
- Domina todas as runas através das cartas
- Descobre a verdade sobre o "Jogo Cósmico"
- Escolhe o destino dos mundos

### Personagem Principal

**Nome**: Aberto à escolha do jogador
- **Classe Inicial**: Duelista Novato (Tier 1)
- **Habilidade Especial**: Canalização de Cartas-Runa
- **Progressão**: Evolui através de experiência e desafios

### NPCs Principais

| NPC | Mundo | Papel | Segredo |
|-----|-------|-------|---------|
| **Mystica** | Medieval | Sábia Arcana | Guardiã da primeira Runa |
| **Cipher** | Moderno | Hacker Renegado | Descobriu o padrão das cartas |
| **Apex** | Futurista | IA Despertada | Guardião do conhecimento ancestral |
| **The Observer** | Todos | Figura Misteriosa | Criador do Jogo? |

---

## 3. ⚙️ MECÂNICAS DE JOGO

### 3.1 Sistema de Movimento e Exploração

**Câmera Isométrica**
- Visão top-down isométrica (ângulo 45°)
- Câmera suave que acompanha o jogador
- Zoom dinâmico em locais específicos

**Movimento do Jogador**
- Controles: WASD ou Setas Direcionais
- Grid-based com movimento suave
- Colisão com obstáculos
- Animações direcionais

**Áreas Exploráveis**
- 3 Mundos principais (Medieval, Moderno, Futurista)
- 5-7 mapas por mundo
- Portais conectando os mundos
- Locais Sagrados (pontos de poder)

### 3.2 Sistema de Cartas-Runa

**O Que São as Cartas-Runa**
- Artefatos mágicos que contêm essência de runas ancestrais
- Cada carta possui **atributos** e **naturezas elementais**
- Sistema de **tiers** baseado na evolução do jogador
- Usadas como habilidades especiais em combate e exploração

**Estrutura de uma Carta-Runa**
```csharp
public class CartaRuna
{
    public string nome;
    public int tier; // 1-5 (desbloqueado por level do jogador)
    public int[] atributos = new int[4]; // Força, Ataque, Defesa, Agilidade
    public Natureza[] naturezas; // Até 2 naturezas elementais
    public string efeitoEspecial;
    public Sprite artwork;
}
```

**Sistema de Naturezas (18 Tipos)**
| Natureza | Descrição | Vantagem Sobre |
|----------|-----------|---------------|
| Fogo | Poder destrutivo | Biológico, Gelo |
| Água | Adaptação fluida | Fogo, Terrestre |
| Gelo | Controle preciso | Água, Aéreo |
| Metal | Defesa sólida | Biológico, Tóxico |
| Biológico | Evolução natural | Elétrico, Mecânico |
| Sombrio | Poderes ocultos | Luz, Psíquico |
| Luz | Energia pura | Sombrio, Fantasma |
| Arcano | Magia ancestral | Mecânico, Divino |
| Terrestre | Força da terra | Aéreo, Elétrico |
| Aéreo | Velocidade etérea | Terrestre, Metal |
| Elétrico | Energia instantânea | Água, Mecânico |
| Veneno | Debuff progressivo | Biológico, Psíquico |
| Psíquico | Controle mental | Sombrio, Fantasma |
| Rádio | Energia nuclear | Mecânico, Tóxico |
| Tóxico | Corrupção | Biológico, Divino |
| Divino | Poder sagrado | Sombrio, Arcano |
| Mecânico | Tecnologia | Biológico, Aéreo |
| Fantasma | Existência etérea | Psíquico, Divino |

**Sistema de Vantagens**
- Cartas com naturezas vantajosas ganham **+15% buff** no atributo relevante
- Cartas com naturezas desvantajosas sofrem **-15% debuff**
- Combinações de 2 naturezas criam efeitos únicos

### 3.3 Sistema de Progressão e Tiers

**Níveis do Jogador**
- **Level 1-10**: Tier 1 (Cartas básicas)
- **Level 11-20**: Tier 2 (Cartas intermediárias)
- **Level 21-30**: Tier 3 (Cartas avançadas)
- **Level 31-40**: Tier 4 (Cartas raras)
- **Level 41+**: Tier 5 (Cartas lendárias)

**Como Evoluir**
- **Experiência**: Derrotar inimigos, completar quests
- **Cartas Coletadas**: Cada nova carta dá EXP bônus
- **Desafios**: Locais sagrados e bosses dão EXP massiva
- **Runas Reveladas**: Grandes marcos de progressão

**Deck do Jogador**
- **Máximo**: 9 cartas equipadas
- **Ativo**: 6 cartas em combate
- **Reserva**: 3 cartas para substituição
- **Regras**: Só pode equipar tiers que desbloqueou

### 3.4 Sistema de Combate Turn-Based

**Estrutura**
```
1. Iniciativa: Determinada por Agilidade + naturezas
2. Turno do Jogador: Escolher carta para usar como habilidade
3. Turno do Inimigo: IA executa ação
4. Repetir até vencedor
```

**Uso de Cartas em Combate**
- Cada carta equipada vira uma **habilidade especial**
- Atributos da carta influenciam o dano/efeito
- Naturezas aplicam buffs/debuffs automáticos
- Mana limitada por tier das cartas

**Ações Disponíveis**
- **Ataque Básico**: Sem custo de mana
- **Carta-Habilidade**: Usa mana baseado no tier
- **Defesa**: Reduz dano recebido
- **Troca de Carta**: Substitui carta ativa (1 turno)

### 3.5 Sistema de Coleção

**Tipos de Cartas**
- **Comuns**: Encontradas facilmente (Tier 1-2)
- **Raras**: Em tesouros e derrotar inimigos (Tier 3-4)
- **Lendárias**: Só em locais sagrados (Tier 5)
- **Especiais**: Recompensas de quests únicas

**Coleção por Mundo**
- **Medieval**: Cartas de magia arcana e guerreiros
- **Moderno**: Cartas tecnológicas e corporativas
- **Futurista**: Cartas cibernéticas e transcendentais

**Álbum de Cartas**
- Interface para ver todas as cartas coletadas
- Estatísticas detalhadas
- Possibilidade de "fusionar" cartas para upgrades

### 3.6 Sistema de Captura de Criaturas

**O Ritual de Fusão Mágica**
Após o despertar, o jogador descobre que criaturas místicas espalhadas pelos mundos carregam essências mágicas puras. Através de um ritual especial, essas essências podem ser fundidas e transformadas em novas cartas-runa, expandindo o arsenal do duelista.

**Como Funciona a Captura**
- **Encontro**: Criaturas aparecem em áreas selvagens ou durante exploração
- **Combate Turn-Based**: Batalha estratégica onde o jogador usa cartas para reduzir o "Vigor" da criatura
- **Captura**: Quando o vigor chega a zero, a essência é extraída e transformada em carta
- **Sucesso Variável**: Taxa de sucesso baseada na compatibilidade de naturezas e tier do jogador

**Atributos das Criaturas**
- **Vigor**: Pontos de vida/resistência da criatura
- **Naturezas**: Até 2 tipos elementais (mesmos 18 do sistema de cartas)
- **Resistências**: Fraquezas e vantagens contra naturezas específicas
- **Recompensa**: Carta gerada baseada na criatura capturada

**Tipos de Criaturas por Mundo**
- **Medieval**: Dragões, Fadas, Golem, Unicórnios
- **Moderno**: Ciborgues selvagens, Entidades digitais, Mutantes
- **Futurista**: Constructos quânticos, Seres transcendentais, IA despertadas

**Mecânica de Combate de Captura**
```
1. Iniciativa: Jogador sempre começa
2. Turno do Jogador: Usar carta para atacar ou debuffar
3. Turno da Criatura: Contra-ataque baseado em IA simples
4. Repetir até vigor = 0 ou jogador desistir
```

**Recompensas da Captura**
- **Carta Nova**: Baseada na criatura (tier 1-3 inicialmente)
- **Experiência**: Bônus EXP por captura bem-sucedida
- **Materiais**: Essências para upgrades ou fusões
- **Descobertas**: Lore sobre as criaturas e suas origens

### 3.7 Sistema de Moeda e Marketplace

**O Moeda Universal**
- Nome: **Soul Coin**
- Obtenida: Derrotar inimigos, completar quests, vender cartas
- Uso: Comprar cartas, materiais, potions, serviços
- Conversão: Sem PAC direto (foco em gameplay e progresso)

**Regras de Recompensa de Soul Coin**
- Toda batalha vencida contra **NPC** recompensa Soul Coin.
- Toda batalha vencida contra **Criatura** recompensa Soul Coin.
- Toda **Missão** (principal ou secundária) recompensa Soul Coin.
- Captura bem-sucedida concede bônus adicional de Soul Coin.

**Marketplace Local - NPC Merchants**

Existem três tipos de NPCs vendedores em cada mundo:

| Tipo | Nome | Mundo | Estoque | Preços |
|------|------|-------|---------|--------|
| **Lojista Comum** | Mercador Ambulante | Todos | Cartas Tier 1-2 | 100-500 moedas |
| **Especialista** | Sábio da Runas | Todos | Cartas Tier 2-3 | 500-2000 moedas |
| **Raro** | Guardião Antigo | Locais Sagrados | Cartas Tier 4-5 | 2000-5000 moedas |

**Mechânica de Compra Local**
- Cada NPC tem estoque limitado que reseta a cada ciclo (in-game day)
- Preço fixo definido pelo NPC
- Transação instantânea
- Pode-se vender cartas duplicadas para o NPC (valor = 25% do preço de venda)

**Marketplace Online - Jogador para Jogador**

Jogadores podem listar cartas para venda em um mercado global:

**Funcionalidades**:
- **Vender**: Listar carta com preço customizável
- **Comprar**: Ver todas as cartas à venda de outros jogadores
- **Busca Avançada**: Filtrar por tier, natureza, preço
- **Negociação**: Oferecer preço diferente (vendor pode aceitar/rejeitar)
- **Taxa de Transação**: 10% do preço vai para o servidor (sistema de taxa)

**Proteção contra Exploração**:
- Preço mínimo: 50 moedas
- Preço máximo: 10.000 moedas
- Limite de listagens simultâneas: 20 cartas por player
- Timeout de listagem: 30 dias (auto-remove se não vendida)
- Limite de transações/dia: 50 (anti-botting)

**Sistema de Reputação** (Online Market)
- Comprador satisfeito: +1 ⭐ (máximo 5)
- Reclamação de fraude: -2 ⭐
- Negociante confiável: Ícone especial no marketplace
- Reputação baixa (<2 ⭐): Sem permissão de vender

**Sinergias Comerciais**

Ao vender cartas de mesma natureza/tier:
- **Bônus de Comprador**: -5% desconto ao comprar 3+ cartas
- **Prêmio de Vendedor**: +10% se 5+ vendas em 7 dias

---

## 4. 🌍 DESIGN DOS MUNDOS

### Mundo 1: MUNDO ANTIGO

**Tema**: Reinos medievais com magia arcana

**Cartas Exclusivas**
- **Cavaleiro Sagrado** (Luz, Divino) - Tier 3
- **Mago das Sombras** (Arcano, Sombrio) - Tier 4
- **Dragão Ancestral** (Fogo, Aéreo) - Tier 5

**Inimigos**: Guerreiros, Magos, Criaturas Míticas

### Mundo 2: ERA MODERNA

**Tema**: Megacidades corporativas e tecnologia

**Cartas Exclusivas**
- **Ciborgue Hacker** (Mecânico, Elétrico) - Tier 3
- **Executivo Sombrio** (Psíquico, Tóxico) - Tier 4
- **IA Suprema** (Arcano, Mecânico) - Tier 5

**Inimigos**: Cyborgs, Drones, Executivos Corruptos

### Mundo 3: ERA FUTURISTA

**Tema**: Impérios cibernéticos e transcendência

**Cartas Exclusivas**
- **Entidade Digital** (Elétrico, Psíquico) - Tier 3
- **Guardião Quântico** (Rádio, Arcano) - Tier 4
- **Ser Transcendental** (Divino, Fantasma) - Tier 5

**Inimigos**: Entidades Digitais, Constructos, Seres Transcendentais

---

## 5. 🎯 OBJETIVOS E PROGRESSÃO

### Objetivos Principais
- [ ] Alcançar Level 50 e desbloquear todas as cartas
- [ ] Coletar todas as 200+ cartas do jogo
- [ ] Revelar todas as 9 runas através das cartas
- [ ] Completar a coleção de cada mundo
- [ ] Derrotar o boss final usando deck lendário

### Sistema de Recompensas
- **Novas Cartas**: A cada level milestone
- **Poderes Especiais**: Habilidades únicas desbloqueadas
- **Locais Sagrados**: Novos mapas e desafios
- **Narrativa**: Revelações sobre o mundo do jogo

---

## 6. 💾 ESTRUTURA DE DADOS

### Save Data Expandido
```json
{
  "playerData": {
    "name": "Nome",
    "level": 25,
    "experience": 15000,
    "currentTier": 3,
    "maxMana": 100
  },
  "cardCollection": {
    "collectedCards": [1, 5, 12, 45...],
    "equippedDeck": [1, 5, 12, 45, 67, 89],
    "reserveCards": [100, 101, 102]
  },
  "creatureCaptures": {
    "capturedCreatures": [
      {"id": 1, "name": "Dragão Menor", "vigor": 50, "naturezas": ["Fogo", "Aereo"]},
      {"id": 5, "name": "Fada da Floresta", "vigor": 30, "naturezas": ["Arcano", "Luz"]}
    ],
    "captureAttempts": 45,
    "successfulCaptures": 32,
    "captureMaterials": {"essenciaPura": 15, "cristalMagico": 8}
  },
  "runesDiscovered": {...},
  "worldProgress": {
    "medieval": {"explored": 85, "cardsFound": 45},
    "modern": {"explored": 60, "cardsFound": 32},
    "futuristic": {"explored": 25, "cardsFound": 12}
  }
}
```

---

## 7. 📋 ESTRUTURA DO PROJETO UNITY

```
SoulDust_CardChronicles/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/
│   │   │   ├── GameManager.cs
│   │   │   ├── PlayerController.cs
│   │   │   ├── CardSystem.cs
│   │   │   ├── NatureSystem.cs
│   │   │   └── ProgressionManager.cs
│   │   │
│   │   ├── Combat/
│   │   │   ├── CombatManager.cs
│   │   │   ├── CardCombat.cs
│   │   │   └── EnemyAI.cs
│   │   │
│   │   ├── World/
│   │   │   ├── WorldManager.cs
│   │   │   ├── PortalSystem.cs
│   │   │   └── SacredPlace.cs
│   │   │
│   │   ├── Cards/
│   │   │   ├── CardDatabase.cs
│   │   │   ├── Card.cs (ScriptableObject)
│   │   │   └── DeckManager.cs
│   │   │
│   │   ├── Creatures/
│   │   │   ├── Creature.cs (ScriptableObject)
│   │   │   ├── CreatureDatabase.cs
│   │   │   ├── CaptureManager.cs
│   │   │   └── CreatureEncounter.cs
│   │   │
│   │   ├── Market/
│   │   │   ├── Currency.cs
│   │   │   ├── MarketItem.cs
│   │   │   ├── NPCMarket.cs
│   │   │   ├── OnlineMarketManager.cs
│   │   │   └── MarketDemo.cs
│   │   │
│   │   ├── UI/
│   │   │   ├── CardUI.cs
│   │   │   ├── DeckBuilderUI.cs
│   │   │   ├── CombatUI.cs
│   │   │   └── CollectionUI.cs
│   │   │
│   │   └── Utils/
│   │       ├── IsometricConverter.cs
│   │       ├── SaveSystem.cs
│   │       ├── Constants.cs
│   │       └── EventManager.cs
│   │
│   ├── ScriptableObjects/
│   │   ├── Cards/ (200+ arquivos .asset)
│   │   ├── Creatures/ (50+ arquivos .asset)
│   │   └── Runes/
│   │
│   ├── Prefabs/
│   │   ├── Player.prefab
│   │   ├── Card.prefab
│   │   ├── Creature.prefab
│   │   ├── Enemy.prefab
│   │   └── Portal.prefab
│   │
│   ├── Scenes/
│   │   ├── MenuPrincipal.unity
│   │   ├── World_Medieval.unity
│   │   ├── World_Modern.unity
│   │   ├── World_Futuristic.unity
│   │   ├── Combat.unity
│   │   └── DeckBuilder.unity
│   │
│   ├── Art/
│   │   ├── Cards/ (200+ sprites)
│   │   ├── Worlds/
│   │   └── UI/
│   │
│   └── Audio/
│       ├── Music/
│       └── SFX/
│
└── ProjectSettings/
```

---

## 8. 🛠️ CRONOGRAMA DE DESENVOLVIMENTO

### Fase 1: Foundation (Semanas 1-4)
- [ ] Sistema básico de cartas e naturezas
- [ ] Movimento isométrico e câmera
- [ ] Interface básica de coleção
- [ ] **Entrega**: Protótipo de exploração + 50 cartas

### Fase 2: Combat & Progression (Semanas 5-8)
- [ ] Sistema de combate turn-based com cartas
- [ ] Sistema de progressão e tiers
- [ ] Deck builder funcional
- [ ] **Entrega**: Combate jogável + progressão

### Fase 2.5: Creature Capture System (Semanas 9-10)
- [ ] Sistema de encontros com criaturas
- [ ] Combate de captura turn-based
- [ ] Transformação de essências em cartas
- [ ] **Entrega**: Mecânica de captura funcional

### Fase 3: World Building (Semanas 11-14)
- [ ] 3 mundos completos com exploração
- [ ] Sistema de portais
- [ ] NPCs e quests
- [ ] **Entrega**: Mundo explorável completo

### Fase 4: Content & Polish (Semanas 15-18)
- [ ] 200+ cartas balanceadas
- [ ] Sistema de runas integrado
- [ ] UI polida e efeitos
- [ ] **Entrega**: Versão Beta

### Fase 5: Final Content (Semanas 19-22)
- [ ] História completa
- [ ] Boss fights e finais alternativos
- [ ] Balanceamento e testes
- [ ] **Entrega**: Versão Final 1.0

---

## 9. 🎨 SISTEMA DE NATUREZAS DETALHADO

### Matriz de Vantagens (Simplificada)
```
Fogo → Biológico, Gelo
Água → Fogo, Terrestre
Gelo → Água, Aéreo
Metal → Biológico, Tóxico
Biológico → Elétrico, Mecânico
Sombrio → Luz, Psíquico
Luz → Sombrio, Fantasma
Arcano → Mecânico, Divino
Terrestre → Aéreo, Elétrico
Aéreo → Terrestre, Metal
Elétrico → Água, Mecânico
Veneno → Biológico, Psíquico
Psíquico → Sombrio, Fantasma
Rádio → Mecânico, Tóxico
Tóxico → Biológico, Divino
Divino → Sombrio, Arcano
Mecânico → Biológico, Aéreo
Fantasma → Psíquico, Divino
```

### Combinações Especiais
- **Fogo + Metal**: "Dragão Forjado" - Buff duplo em ataque
- **Arcano + Psíquico**: "Mente Ancestral" - Controle mental
- **Elétrico + Mecânico**: "Ciborgue" - Regeneração automática

---

## 10. 📝 NOTAS DE DESENVOLVIMENTO

Este GDD integra elementos do card game draft com o RPG isométrico, criando uma experiência única de **exploração + coleção estratégica**.

**Próximas Atualizações do GDD**
- [ ] Balanceamento detalhado das 200+ cartas
- [ ] Sistema de quests integrado
- [ ] Múltiplos finais baseados em escolhas
- [ ] DLCs com novas regiões/cartas
- [ ] Sistema de captura de criaturas detalhado

---

## 11. 📘 GLOSSÁRIO
- **Cartas-Runa**: Cartas mágicas que contêm essências de runas ancestrais e são usadas como habilidades.
- **Duelista Dimensional**: Protagonista com sensibilidade à energia das runas e habilidade de abrir portais.
- **Naturezas**: Elementos usados para determinar vantagens, desvantagens e efeitos específicos das cartas.
- **Runas**: Poderes ancestrais que emergem quando conjuntos de cartas são reunidos e desafios são concluídos.
- **Locais Sagrados**: Posições especiais nos mundos onde runas podem ser reveladas e desafios finais ocorrem.
- **Soul Coin**: Moeda principal do jogo usada para comprar cartas, materiais e serviços.
- **Marketplace Local**: Vendedores NPCs com estoques limitados e preços fixos.
- **Marketplace Online**: Sistema de comércio jogador-a-jogador com listagens, reputação e taxas.
- **Tier**: Nível de rareza/poder de cartas e criaturas, desbloqueado conforme o jogador sobe de nível.

## 12. 🧭 PLANEJAMENTO ESSENCIAL
- Definir claramente o objetivo de cada mundo e quais cartas/runas são exclusivas de cada região.
- Especificar a progressão exata de níveis e tiers para evitar desequilíbrio de release de conteúdo.
- Detalhar o design das quests principais e secundárias, incluindo recompensas e dependências.
- Mapear a jornada do jogador desde o início até os finais possíveis.
- Especificar a interação entre captura de criaturas, geração de cartas e economia interna.
- Planejar a UI mínima necessária para combate, coleção, marketplace e captura.
- Definir o modelo de salvamento e persistência de dados (inventário, progresso, mercado online).
- Identificar métricas de balanceamento (poder de cartas, preço, frequência de encontros, XP).
- Priorizar conteúdo essencial para o primeiro protótipo versus conteúdo de expansão.
- Validar requisitos técnicos de engine, assets e scripts antes de construção do protótipo.

## 12.1 ✅ Pendências de Planejamento da Parte 1
- Definir as histórias únicas de cada mundo, mantendo o mistério dos portais até o meio/final.
- Definir como cada mundo revela o colapso e o plano supremo.
- Mapear como quests principais e secundárias suportam a descoberta da lore sem expor o cataclisma no início.
- Confirmar o papel da Soul Dust de criaturas na progressão para acesso às Runas.
- Documentar objetivos específicos de cada mundo antes e durante a revelação do plot.

---

**Data de Criação**: 7 de Abril, 2026
**Última Atualização**: 7 de Abril, 2026
**Status**: Adaptado e Pronto para Desenvolvimento
**Versão**: 2.2 - Marketplace & Economy System
**Título Global**: Soul Dust
- Viaja através de portais para os 3 mundos
- Coleta cartas específicas em cada região
- Descobre NPCs que guardam conhecimento sobre as Runas
- Enfrenta guardiões e desafios únicos em cada área

**Ato 3 - A Revelação**
- Encontra os Locais Sagrados onde as Runas verdadeiramente residem
- Compreende que o "Jogo" é um mecanismo de contenção mágica
- Tem a opção de:
  - **Controlar as Runas** (Poder absoluto)
  - **Libertar as Runas** (Liberdade dos mundos)
  - **Destruir as Runas** (Caos total)

### Personagem Principal

**Nome**: Aberto à escolha do jogador
- **Profissão Inicial**: Jogador de cartas comum (qualquer mundo)
- **Habilidade Especial**: Sensibilidade à magia das Runas
- **Motivação**: Descobrir a verdade por trás do Jogo e dos portais

### NPCs Principais

| NPC | Mundo | Papel | Segredo |
|-----|-------|-------|---------|
| **Mystica** | Medieval | Sábia Arcana | Guardião da primeira Runa |
| **Cipher** | Moderno | Hacker Renegado | Descobriu o padrão das cartas |
| **Apex** | Futurista | IA Despertada | Guardião do conhecimento ancestral |
| **The Observer** | Todos | Figura Misteriosa | Criador do Jogo? |

---

## 4. 🌍 DESIGN DOS MUNDOS

### Mundo 1: ERA ANTIGA

**Tema**: Mundo rústico com influências egípcias e feudalismo medieval, imerso em misticismo sombrio.

**História do Mundo**
Este mundo parece isolado e primitivo após o cataclisma. A ruptura nasceu quando uma força-tarefa investigativa chegou a um local onde uma criatura estranha surgiu e algo inquietante emergiu no ar. Como os habitantes ainda não eram Despertos, eles não reconheceram que aquilo era uma ruptura no tempo-espaço.

Após essa descoberta, moradores começaram a adoecer e a ser internados, pois estavam passando pelo processo de despertar. Com o passar do tempo, essa febre de despertar se espalha, criando medo e suspeita.

No início do jogo, os portais permanecem um mistério. Cada mundo acreditará que o colapso foi causado por um dos outros mundos, aumentando o atrito político e cultural. A verdade só se revela no meio/final da história: a ruptura foi provocada por uma força antiga, independente dos três mundos.

**Características Visuais**
- Arquitetura de pedra, templos antigos e construções rústicas
- Mistura de símbolos egípcios com castelos e vilarejos medievais
- Paleta de cores sombrias com dourado envelhecido, areia e tons de marrom
- Atmosfera mística, névoa dourada e símbolos rúnicos em pilares antigos

**Áreas Principais**
1. **Tenya - Primeira Vila**: Aldeia de entrada, onde o jogador começa e encontra os primeiros sinais de doenças estranhas.
2. **Várzea dos Antepassados**: Região agrícola com templos menores e fazendas assombradas.
3. **Ruínas do Olho Celeste**: Antigo observatório e local do primeiro surgimento da criatura.
4. **Templo da Antiguidade**: Local Sagrado onde a Runa da Proteção começa a ser revelada.
5. **Torre do Clérigo**: Centro de estudo espiritual e local sagrado para a Runa da Sabedoria.
6. **Covil da Fenda**: Local sombrio ligado ao evento do cataclisma e à reflexão sobre o verdadeiro plano ancestral.

### Região 1 de 3 (Sul da Europa Medieval) - Arco das 6 Vilas

**Contexto Regional**
- Região costeira e agrícola inspirada no sul da Europa medieval (portos de pedra, vinhedos secos, estradas romanas antigas, capelas fortificadas).
- Forte contraste entre fé popular, medo do despertar e superstição sobre Soul Dust.

**Vilas da Região 1 (ordem narrativa)**
1. **Vila 1 - Tenya do Sal**
  - **Função**: Introdução do jogador e tutorial curto de exploração.
  - **Enredo**: rumores de febre do despertar e ataques noturnos; durante a criação do personagem (questionário de origem), o jogador descobre sua **natureza nativa de Soul Dust**. Após recolher pistas na praça, recebe ordem para seguir por uma rota restrita.

2. **Vila 2 - Valecardo**
  - **Função**: Primeiro núcleo de investigação social.
  - **Enredo**: moradores relatam uma "mulher louca" na Vila 4 que fala em "aprisionar essência"; a rota comum foi fechada pelas guardas locais devido às mortes causadas por criaturas, então apenas uma **rota secreta entre Vila 1 e Vila 2** permanece ativa.

3. **Vila 3 - Pedra Moura**
  - **Função**: Escalada de conflito antes da descoberta da captura.
  - **Enredo**: emboscadas de cultistas e criaturas alteradas por Soul Dust; o jogador enfrenta combates curtos, sobe rapidamente até **nível 5** e coleta **fragmentos de Soul Dust** usados na fabricação do artefato de captura Tier 1.

4. **Vila 4 - Santa Vespera**
  - **Função**: Virada mecânica e narrativa da Região 1.
  - **Enredo**: a "louca" (pesquisadora isolada) ensina a montar o **Artefato de Captura Tier 1** com os fragmentos coletados e formaliza a primeira captura; o aprendizado revela que fusão de Soul Dust pode servir a propósitos além de criar criaturas.

5. **Vila 5 - Monte Clérigo**
  - **Função**: Consolidação de conhecimento e prova espiritual.
  - **Enredo**: líderes religiosos tentam controlar a prática de captura; o jogador precisa provar que a técnica não corrompe a alma e ganha acesso a rituais ligados às Runas.

6. **Vila 6 - Vigília da Fenda**
  - **Função**: Pré-clímax da Região 1 e transição para o próximo arco.
  - **Enredo**: vilarejo fronteiriço próximo às zonas da fenda; ataques se intensificam, surge uma criatura anômala e o jogador termina a região com gancho direto para os Locais Sagrados e para a Região 2.

**Regras de Progressão da Região 1**
- A captura **não existe** para o jogador até chegar à **Vila 4**.
- Entre Vila 2 e Vila 4, a progressão é rápida: combates essenciais, coleta de fragmentos e avanço até nível 5.
- Vila 1 e Vila 2 não ficam totalmente exploráveis no início; após a Vila 2, o jogador segue de **carroça escoltada** até a Vila 4 para evitar rotas infestadas.
- Após a Vila 4, o mapa da Região 1 fica aberto para exploração livre; a narrativa passa a usar **caminho recomendado por nível/tier** (soft guidance, sem travas duras).
- O objetivo da Região 1 é sair do estado de "boato e medo" para "domínio inicial da Soul Dust".

**Inimigos**
- Guerreiros rústicos, cultistas, bestas de areia, espectros antigos

**NPCs Importantes**
- **Mystica**: Sábia arcana que protege o conhecimento ancestral.
- **Sir Aldric**: Cavaleiro guardião que investiga o surto de despertar.
- **Elara**: Mensageira espiritual que ajuda o jogador a compreender a Soul Dust.

**Tamanho do Mundo e Diversidade de Criaturas**
- O mundo antigo terá um primeiro mapa denso com pelo menos **27 criaturas distintas** no nível inicial.
- As 18 espécies base são obrigatórias em todos os três mundos; cada mundo recebe variações locais dessas espécies.
- **Criaturas híbridas** são exclusivas de cada mundo.
- Isso permite um ecossistema rico em opções sem perder identidade local.

**Opções de Soul Dust por Mundo**
- Base de 18 espécies nativas comuns.
- 6-8 espécies híbridas específicas deste mundo.
- 3-4 entidades raras/legado ligadas ao cataclisma e às Runas.
- Além das criaturas físicas, o sistema de **fusões de Soul Dust** amplia o número de opções para cerca de **400-600 opções totais por mundo**.
- Cada mundo terá suas próprias combinações de Soul Dust e formas regionais de criaturas baseadas nas 18 naturezas.

**Distribuição de Tier em Pirâmide**
- **Tier 1**: 10 criaturas comuns e acessíveis no início do mapa.
- **Tier 2**: 6 criaturas menos comuns, obtidas em áreas médias.
- **Tier 3**: 4 criaturas avançadas em regiões perigosas.
- **Tier 4**: 3 criaturas raras em locais secretos ou sagrados.
- **Tier 5**: 2 criaturas lendárias, ligadas ao cataclisma e ao ritual de captura mais complexo.

**Fusão de Soul Dust**
- O jogador pode capturar a Soul Dust de criaturas Tier 1 e combinar duas dessas essências para gerar uma nova criatura Tier 2.
- Esse sistema de mistura garante que a progressão de coleção seja profunda e permita tantas variações quanto desejado.
- As fusões podem gerar novas criaturas híbridas ou versões melhoradas de espécies base, aumentando a faixa de opções estratégicas.

**Distribuição de Naturezas por Tier (Mundo Antigo)**
Com base nos percentuais fornecidos, cada natureza recebe variações proporcionais ao seu percentual (100% = 10 variações por natureza). O total de variações por tier é a soma das variações de todas as naturezas, reduzindo o número total do mundo antigo de um máximo teórico de 630 para algo mais gerenciável. Para tiers superiores, aplicamos mínimo 1 variação para naturezas principais onde obrigatório.

- **Tier 1** (92 variações totais):
  - Fogo: 10 variações (100%)
  - Água: 10 variações (100%)
  - Biológico: 10 variações (100%)
  - Terrestre: 10 variações (100%)
  - Aéreo: 8 variações (80%)
  - Veneno: 7 variações (70%)
  - Sombrio: 5 variações (50%)
  - Luz: 5 variações (50%)
  - Gelo: 4 variações (40%)
  - Elétrico: 4 variações (40%)
  - Mecânico: 4 variações (40%)
  - Psíquico: 3 variações (30%)
  - Metal: 3 variações (30%)
  - Arcano: 2 variações (20%)
  - Rádio: 2 variações (20%)
  - Tóxico: 2 variações (20%)
  - Divino: 1 variação (10%)
  - Fantasma: 2 variações (20%)

  **Criaturas Híbridas:** 20 espécies (100% da tabela de híbridos), cada uma com 3 variações, total 60 IDs únicos de criaturas.
    1. Fogo + Água: Elemental Flamewave
    2. Fogo + Biológico: Burning Vine
    3. Água + Terrestre: Mud Golem
    4. Biológico + Aéreo: Winged Beetle
    5. Terrestre + Veneno: Poison Earthworm
    6. Aéreo + Sombrio: Shadow Hawk
    7. Veneno + Luz: Radiant Serpent
    8. Sombrio + Fogo: Dark Ember
    9. Luz + Água: Holy Stream
    10. Biológico + Terrestre: Root Beast
    11. Fogo + Terrestre: Lava Rock
    12. Água + Aéreo: Storm Cloud
    13. Biológico + Veneno: Toxic Flower
    14. Terrestre + Sombrio: Grave Soil
    15. Aéreo + Luz: Celestial Bird
    16. Veneno + Sombrio: Night Venom
    17. Fogo + Luz: Blazing Light
    18. Água + Biológico: Aqua Plant
    19. Terrestre + Aéreo: Sandstorm
    20. Sombrio + Luz: Twilight Entity

- **Tier 2** (52 variações totais):
  - Fogo: 6 variações (100%)
  - Água: 6 variações (100%)
  - Biológico: 6 variações (100%)
  - Terrestre: 6 variações (100%)
  - Aéreo: 5 variações (80%)
  - Veneno: 4 variações (70%)
  - Sombrio: 3 variações (50%)
  - Luz: 3 variações (50%)
  - Gelo: 2 variações (40%)
  - Elétrico: 2 variações (40%)
  - Mecânico: 2 variações (40%)
  - Psíquico: 2 variações (30%)
  - Metal: 2 variações (30%)
  - Arcano: 1 variação (20%)
  - Rádio: 1 variação (20%)
  - Tóxico: 1 variação (20%)
  - Divino: 1 variação (10%)
  - Fantasma: 1 variação (20%)

  **Criaturas Híbridas:** 20 espécies (100% da tabela de híbridos), cada uma com 2 variações, total 40 IDs únicos de criaturas.
    1. Fogo + Água: Elemental Flamewave
    2. Fogo + Biológico: Burning Vine
    3. Água + Terrestre: Mud Golem
    4. Biológico + Aéreo: Winged Beetle
    5. Terrestre + Veneno: Poison Earthworm
    6. Aéreo + Sombrio: Shadow Hawk
    7. Veneno + Luz: Radiant Serpent
    8. Sombrio + Fogo: Dark Ember
    9. Luz + Água: Holy Stream
    10. Biológico + Terrestre: Root Beast
    11. Fogo + Terrestre: Lava Rock
    12. Água + Aéreo: Storm Cloud
    13. Biológico + Veneno: Toxic Flower
    14. Terrestre + Sombrio: Grave Soil
    15. Aéreo + Luz: Celestial Bird
    16. Veneno + Sombrio: Night Venom
    17. Fogo + Luz: Blazing Light
    18. Água + Biológico: Aqua Plant
    19. Terrestre + Aéreo: Sandstorm
    20. Sombrio + Luz: Twilight Entity

- **Tier 3** (36 variações totais):
  - Fogo: 4 variações (100%)
  - Água: 4 variações (100%)
  - Biológico: 4 variações (100%)
  - Terrestre: 4 variações (100%)
  - Aéreo: 3 variações (80%)
  - Veneno: 3 variações (70%)
  - Sombrio: 2 variações (50%)
  - Luz: 2 variações (50%)
  - Gelo: 2 variações (40%)
  - Elétrico: 2 variações (40%)
  - Mecânico: 2 variações (40%)
  - Psíquico: 1 variação (30%)
  - Metal: 1 variação (30%)
  - Arcano: 1 variação (20%)
  - Rádio: 1 variação (20%)
  - Tóxico: 1 variação (20%)
  - Divino: 1 variação (10%)
  - Fantasma: 1 variação (20%)

  **Criaturas Híbridas:** 20 espécies (100% da tabela de híbridos), cada uma com 2 variações, total 40 IDs únicos de criaturas.
    1. Fogo + Água: Steam Beast
    2. Fogo + Biológico: Cinderbloom
    3. Água + Terrestre: Quake Wave
    4. Biológico + Aéreo: Thornwing
    5. Terrestre + Veneno: Venomous Boulder
    6. Aéreo + Sombrio: Eclipse Raven
    7. Veneno + Luz: Purifying Viper
    8. Sombrio + Fogo: Inferno Shade
    9. Luz + Água: Aqua Halo
    10. Biológico + Terrestre: Grove Guardian
    11. Fogo + Terrestre: Magma Titan
    12. Água + Aéreo: Hurricane Spirit
    13. Biológico + Veneno: Carnivorous Bloom
    14. Terrestre + Sombrio: Cryptic Earth
    15. Aéreo + Luz: Radiant Eagle
    16. Veneno + Sombrio: Shadow Toxin
    17. Fogo + Luz: Solar Flare
    18. Água + Biológico: Kelp Monster
    19. Terrestre + Aéreo: Desert Whirlwind
    20. Sombrio + Luz: Dusk Phantom

- **Tier 4** (29 variações totais):
  - Fogo: 3 variações (100%)
  - Água: 3 variações (100%)
  - Biológico: 3 variações (100%)
  - Terrestre: 3 variações (100%)
  - Aéreo: 2 variações (80%)
  - Veneno: 2 variações (70%)
  - Sombrio: 2 variações (50%)
  - Luz: 2 variações (50%)
  - Gelo: 1 variação (40%)
  - Elétrico: 1 variação (40%)
  - Mecânico: 1 variação (40%)
  - Psíquico: 1 variação (30%)
  - Metal: 1 variação (30%)
  - Arcano: 1 variação (20%)
  - Rádio: 1 variação (20%)
  - Tóxico: 1 variação (20%)
  - Divino: 1 variação (10%)
  - Fantasma: 1 variação (20%)

  **Criaturas Híbridas:** 20 espécies (100% da tabela de híbridos), cada uma com 1 variação, total 20 IDs únicos de criaturas.
    1. Fogo + Água: Vapor Titan
    2. Fogo + Biológico: Flamewood
    3. Água + Terrestre: Tidal Earth
    4. Biológico + Aéreo: Aero Bloom
    5. Terrestre + Veneno: Toxic Soil
    6. Aéreo + Sombrio: Void Wing
    7. Veneno + Luz: Blessed Poison
    8. Sombrio + Fogo: Eternal Flame
    9. Luz + Água: Sacred Water
    10. Biológico + Terrestre: Forest Colossus
    11. Fogo + Terrestre: Volcanic Rock
    12. Água + Aéreo: Storm Surge
    13. Biológico + Veneno: Deadly Thorns
    14. Terrestre + Sombrio: Underworld
    15. Aéreo + Luz: Angel Wing
    16. Veneno + Sombrio: Dark Venom
    17. Fogo + Luz: Holy Fire
    18. Água + Biológico: Aquatic Flora
    19. Terrestre + Aéreo: Mountain Wind
    20. Sombrio + Luz: Balance Entity

- **Tier 5** (23 variações totais):
  - Fogo: 2 variações (100%)
  - Água: 2 variações (100%)
  - Biológico: 2 variações (100%)
  - Terrestre: 2 variações (100%)
  - Aéreo: 2 variações (80%)
  - Veneno: 1 variação (70%)
  - Sombrio: 1 variação (50%)
  - Luz: 1 variação (50%)
  - Gelo: 1 variação (40%)
  - Elétrico: 1 variação (40%)
  - Mecânico: 1 variação (40%)
  - Psíquico: 1 variação (30%)
  - Metal: 1 variação (30%)
  - Arcano: 1 variação (20%)
  - Rádio: 1 variação (20%)
  - Tóxico: 1 variação (20%)
  - Divino: 1 variação (10%)
  - Fantasma: 1 variação (20%)

  **Criaturas Híbridas:** 20 espécies (100% da tabela de híbridos), cada uma com 1 variação, total 20 IDs únicos de criaturas.
    1. Fogo + Água: Inferno Wave
    2. Fogo + Biológico: Pyro Bloom
    3. Água + Terrestre: Aqua Stone
    4. Biológico + Aéreo: Winged Thorn
    5. Terrestre + Veneno: Earth Poison
    6. Aéreo + Sombrio: Dark Feather
    7. Veneno + Luz: Light Toxin
    8. Sombrio + Fogo: Shadow Fire
    9. Luz + Água: Water Light
    10. Biológico + Terrestre: Root Monster
    11. Fogo + Terrestre: Fire Earth
    12. Água + Aéreo: Water Wing
    13. Biológico + Veneno: Poison Plant
    14. Terrestre + Sombrio: Dark Earth
    15. Aéreo + Luz: Light Wing
    16. Veneno + Sombrio: Dark Poison
    17. Fogo + Luz: Fire Light
    18. Água + Biológico: Water Plant
    19. Terrestre + Aéreo: Earth Wing
    20. Sombrio + Luz: Dark Light

  **Criatura Única no Mundo (Entidade Híbrida Tripla):**
  - **Força Ancestral** (Fogo + Água + Biológico): Criatura lendária do cataclisma, guardiã da fenda tempo-espaço.



### Mundo 2: ERA MODERNA

**Tema**: Megacidades corporativas e tecnologia controlada

**Características Visuais**
- Arranha-céus e centros urbanos
- Cores frias (cinza, azul, vermelho neon)
- Cyberpunk/Biopunk
- Hologramas e interfaces digitais

**Áreas Principais**
1. **Neo-Tóquio**: Megacidade de partida
2. **Rede Corporativa**: Prédios corporativos conectados
3. **Favela Digital**: Zona de contato com subculturas
4. **Laboratório Secreto**: Local Sagrado (Runa 1)
5. **Centro de Dados**: Local Sagrado (Runa 2)
6. **Virtual Reality Nexus**: Local Sagrado (Runa 3)

**Inimigos**
- Drone, Cyborg, Executor Corporativo, Vírus IA

**NPCs Importantes**
- **Cipher**: Hacker renegado
- **Dr. Vex**: Cientista ambíguo
- **Luna**: Especialista em dados antigos

---

### Mundo 3: ERA FUTURISTA

**Tema**: Impérios cibernéticos e transcendência tecnológica

**Características Visuais**
- Estruturas de energia pura
- Cores vibrantes (roxo, ciano, verde brilhante)
- Geometria impossível
- Efeitos surreais

**Áreas Principais**
1. **Syn-Metropolis**: Cidade flutuante de partida
2. **Aracnóide-Vivo**: Estrutura orgânica-tecnológica
3. **Plataforma Orbital**: Estação espacial
4. **Câmara Primordial**: Local Sagrado (Runa 1)
5. **Núcleo Divino**: Local Sagrado (Runa 2)
6. **Singularidade**: Local Sagrado (Runa 3)

**Inimigos**
- Servidor Combatente, Entidade Planar, Sentinela Suprema

**NPCs Importantes**
- **Apex**: IA despertada
- **Void**: Entidade multidimensional
- **Echo**: Testemunha do passado ancestral

---

## 5. 🎯 OBJETIVOS E PROGRESSÃO

### Objetivos Principais (Meta)
- [ ] Localizar os 9 Locais Sagrados
- [ ] Revelar todas as 9 Runas
- [ ] Dominar ou Liberar o poder das Runas
- [ ] Descobrir a verdade sobre "The Observer"

### Objetivos por Ato

**Ato 1: Despertar**
- [ ] Completar tutorial de combate e movimento
- [ ] Aprender seu primeiro feitiço
- [ ] Entender o sistema de cartas
- [ ] Encontrar primeiro portal

**Ato 2: A Jornada**
- [ ] Explorar completamente 1 mundo (coletar 3 Runas)
- [ ] Explorar os outros 2 mundos (coletar 6 Runas)
- [ ] Encontrar todos os NPCs principais
- [ ] Completar pelo menos 50% das side-quests

**Ato 3: Revelação**
- [ ] Reunir conhecimento suficiente sobre as Runas
- [ ] Visitar todos os Locais Sagrados
- [ ] Enfrentar "The Observer"
- [ ] Escolher o destino dos mundos

---

## 6. 💾 ESTRUTURA DE DADOS

### Formato de Save
```json
{
  "playerData": {
    "name": "Nome do Jogador",
    "level": 15,
    "experience": 5000,
    "health": 100,
    "mana": 50,
    "position": {"x": 10, "y": 20, "world": "medieval"}
  },
  "runesDiscovered": {
    "medieval": [true, false, true],
    "modern": [true, true, false],
    "futuristic": [false, false, false]
  },
  "cardsCollected": [...],
  "spellsLearned": [...],
  "inventory": {...},
  "questProgress": {...}
}
```

---

## 7. 📋 ESTRUTURA DO PROJETO UNITY

```
SoulDust/
├── Assets/
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   ├── Medieval_World.unity
│   │   ├── Modern_World.unity
│   │   ├── Futuristic_World.unity
│   │   └── Combat.unity
│   │
│   ├── Scripts/
│   │   ├── Core/
│   │   │   ├── GameManager.cs
│   │   │   ├── SaveSystem.cs
│   │   │   └── EventManager.cs
│   │   │
│   │   ├── Player/
│   │   │   ├── PlayerController.cs
│   │   │   ├── PlayerStats.cs
│   │   │   └── PlayerInventory.cs
│   │   │
│   │   ├── Combat/
│   │   │   ├── CombatManager.cs
│   │   │   ├── CombatUnit.cs
│   │   │   ├── Spell.cs
│   │   │   └── Enemy.cs
│   │   │
│   │   ├── World/
│   │   │   ├── TileMap.cs
│   │   │   ├── WorldRegion.cs
│   │   │   └── Portal.cs
│   │   │
│   │   ├── Runas/
│   │   │   ├── Runa.cs
│   │   │   ├── RunaManager.cs
│   │   │   └── Card.cs
│   │   │
│   │   ├── NPCs/
│   │   │   ├── NPC.cs
│   │   │   ├── Dialogue.cs
│   │   │   └── DialogueManager.cs
│   │   │
│   │   ├── UI/
│   │   │   ├── UIManager.cs
│   │   │   ├── InventoryUI.cs
│   │   │   ├── CombatUI.cs
│   │   │   └── RunaUI.cs
│   │   │
│   │   └── Utils/
│   │       ├── IsometricConverter.cs
│   │       ├── AudioManager.cs
│   │       └── Constants.cs
│   │
│   ├── Prefabs/
│   │   ├── Player.prefab
│   │   ├── Enemy.prefab
│   │   ├── NPC.prefab
│   │   ├── Portal.prefab
│   │   └── Tile.prefab
│   │
│   ├── Art/
│   │   ├── Sprites/
│   │   │   ├── Medieval/
│   │   │   ├── Modern/
│   │   │   └── Futuristic/
│   │   ├── UI/
│   │   └── VFX/
│   │
│   ├── Audio/
│   │   ├── Music/
│   │   └── SFX/
│   │
│   ├── Data/
│   │   ├── Cards/
│   │   ├── Spells/
│   │   ├── NPCs/
│   │   └── Runas/
│   │
│   └── Resources/
│       └── Saves/
│
└── ProjectSettings/
```

---

## 8. 🛠️ CRONOGRAMA DE DESENVOLVIMENTO

### Fase 1: Fundação (Semanas 1-3)
- [ ] Setup do projeto Unity 2023
- [ ] Sistema de câmera isométrica
- [ ] Movimento básico do jogador
- [ ] Sistema de colisão
- [ ] **Entrega**: Prototipo de movimento

### Fase 2: Mundo (Semanas 4-6)
- [ ] TileMap e mapa Medieval
- [ ] Sistema de portais
- [ ] Mapa Moderno
- [ ] Mapa Futurista
- [ ] **Entrega**: Os 3 mundos exploráveis

### Fase 3: Combate (Semanas 7-9)
- [ ] Sistema de combate turn-based
- [ ] Inimigos básicos
- [ ] UI de combate
- [ ] sistema de spell
- [ ] **Entrega**: Prototipo de combate funcional

### Fase 4: Runas e Magia (Semanas 10-12)
- [ ] Sistema de cartas
- [ ] Sistema de runas
- [ ] 9 Runas implementadas
- [ ] Magia e feitiços
- [ ] **Entrega**: Sistema de runas funcional

### Fase 5: NPCs e Narrativa (Semanas 13-15)
- [ ] Sistema de diálogos
- [ ] NPCs principais (9 NPCs)
- [ ] Side-quests
- [ ] **Entrega**: Narrativa e interação básica

### Fase 6: Polish e Debug (Semanas 16-18)
- [ ] UI refinada
- [ ] Animações
- [ ] Efeitos sonoros
- [ ] Testes e bug fixes
- [ ] **Entrega**: Versão Beta

### Fase 7: Conteúdo Final (Semanas 19-20)
- [ ] Boss fights
- [ ] Final story
- [ ] Última polida
- [ ] **Entrega**: Versão Final Release

---

## 9. 📊 CHECKLIST DE DESENVOLVIMENTO

### Antes de Começar Codificação
- [ ] Assets placeholder criados
- [ ] Estrutura Unity organizada
- [ ] Sistemas core definidos
- [ ] Primeiros scripts boilerplate

### Durante Desenvolvimento
- [ ] Cada feature testado no isolamento
- [ ] Build jogável a cada fase
- [ ] Salvar progresso em commits
- [ ] QA testing diário

### Antes do Release
- [ ] Grafia e dialógos revisados
- [ ] Balanceamento de dificuldade
- [ ] Performance otimizada
- [ ] Relatório de bugs zerado

---

## 10. 🎨 ESTILO VISUAL E TONE

**Estilo Arte**
- Isométrico 2.5D
- Pixel art ou sprite art moderna
- Diferentes estilos visuais por mundo
- Medieval: Magias arcanas com partículas
- Moderno: Holograma/Interface futurista
- Futurista: Efeitos surreais e transcendentes

**Tom de Narrativa**
- Misterioso e investigativo
- Épico quando apropriado
- Momentos sombrios e reflexivos
- Esperança no final

---

## 11. 📝 NOTAS DE DESENVOLVIMENTO

Este GDD é um living document. Será atualizado conforme o desenvolvimento progride.

**Próximas Reuniões de Design**
- [ ] Revisar mecânicas de balanceamento
- [ ] Finalizar todas as artes
- [ ] Definir voice actors para NPCs
- [ ] Roadmap pós-launch (DLCs?)

---

## 12. 🗺️ PLANEJAMENTO DE PRODUÇÃO - MUNDO 1 (ERA ANTIGA)

### 12.1 Objetivo de Produção (MVP do Mundo 1)
- Entregar o loop completo: **explorar → encontrar criatura → vencer → ganhar progresso → desbloquear área/runa**.
- Garantir uma sessão jogável de 20-40 minutos com início, evolução e clímax local.
- Fechar o Mundo 1 na Região 1 com 3 runas desbloqueáveis e gancho narrativo para o Região 2.

### 12.2 Loop Principal do Jogador
1. Entrar em **Tenya** e receber objetivo inicial com NPC guia.
2. Descobrir sua **natureza nativa de Soul Dust** no questionário de criação de personagem.
3. Seguir pela rota secreta entre Vila 1 e Vila 2, enfrentando combates curtos (sem captura).
4. Evoluir rapidamente até nível 5 e coletar fragmentos de Soul Dust.
5. Ser levado de carroça até Vila 4 e fabricar o Artefato de Captura Tier 1 com a mentora local.
6. Desbloquear captura e abrir a exploração livre da Região 1.
7. Prosseguir por caminho recomendado de nível/tier para alcançar Locais Sagrados e Runas.

### 12.3 Gating de Progressão
- **Início da Região 1**: exploração parcial em Vila 1 e Vila 2; sem captura.
- **Rota comum**: fechada pelas guardas por risco alto de criaturas.
- **Rota permitida**: apenas rota secreta Vila 1 → Vila 2.
- **Transição para Vila 4**: viagem guiada de carroça para manter ritmo narrativo.
- **Após Vila 4**: mapa da Região 1 aberto (sem travas duras), com progressão recomendada por nível/tier para facilitar a história.

### 12.4 Estrutura por Arcos (Região 1)
- **Arco 1 - Despertar Guiado (MQ1-MQ4)**: onboarding linear até liberar captura na Vila 4.
- **Arco 2 - Ecos da Essência (MQ5-MQ11)**: progressão aberta, jogador livre para escolher ordem das MQs.
- **Arco 3 - Cânticos dos Sagrados (MQ12-MQ18)**: introduz Locais Sagrados, Grifos Ancestrais e transforma a busca por Runas na Main Quest global.

**Regra de Progressão dos Arcos 2 e 3**
- O jogador pode concluir as MQs em qualquer ordem.
- A história só avança em marcos quando o número mínimo de MQs concluídas é atingido.
- Cada MQ possui 3 desfechos possíveis: **Positivo**, **Neutro** e **Negativo**, alterando recompensas, reputação local e flags narrativas.

### 12.5 Arco 1 - Quests Principais (MQ1-MQ4)
- **MQ1 - Febre do Despertar** (Tenya / Mystica)
  - Meta: investigar sintomas e completar primeiro combate (sem captura).
  - Recompensa: 120 XP + 40 Soul Coin + confirmação da natureza nativa do jogador.
- **MQ2 - Ecos no Campo Antigo** (Várzea / Sir Aldric)
  - Meta: avançar pela rota secreta, derrotar ameaças imediatas e coletar fragmentos de Soul Dust.
  - Recompensa: 180 XP + 70 Soul Coin + 3 Fragmentos de Soul Dust.
- **MQ3 - Olho que Observa** (Ruínas / Elara)
  - Meta: concluir eventos de escolta e alcançar Vila 4 com os fragmentos necessários.
  - Recompensa: 220 XP + 90 Soul Coin + acesso ao tutorial de captura.
- **MQ4 - Santa Vespera: Artefato Desperto** (Vila 4)
  - Meta: fabricar Artefato de Captura Tier 1 e realizar primeira captura oficial em Santa Vespera.
  - Recompensa: 300 XP + 150 Soul Coin + sistema de captura desbloqueado + mapa regional liberado.

### 12.6 Arco 2 - Quests Principais Abertas (MQ5-MQ11)
**Premissa do Arco 2**
- Evoluir o personagem, conhecer metade da região, resolver conflitos de menor peso narrativo e aprender fusão de Soul Dust na **Vila 3** com o **Velho Sábio Orven**.
- Faixa recomendada: **nível 5 a 11**.

**Pré-requisito obrigatório da Vila 3**
- Para iniciar qualquer MQ da **Vila 3** (MQ7, MQ8 e MQ10), o jogador deve concluir primeiro a **MQ7 - A Lição de Orven**.
- Enquanto MQ7 não for concluída, as MQ da Vila 3 ficam visíveis, porém marcadas como **bloqueadas por treinamento de fusão**.

- **MQ5 - Trilhos de Cinza** (Vila 2)
  - Meta: reabrir trecho da estrada com foco logístico e defesa civil.
  - Desfechos:
    - Positivo: rota segura, comércio melhora.
    - Neutro: rota parcial com risco moderado.
    - Negativo: rota falha, surtos de ataque aumentam.
  - Recompensa base: 180 XP + 65 Soul Coin.

- **MQ6 - Registro dos Caídos** (Vila 1)
  - Meta: investigar mortes nas rotas e decidir como reportar ao conselho.
  - Desfechos:
    - Positivo: relatório completo evita pânico.
    - Neutro: relatório incompleto gera desconfiança.
    - Negativo: encobrimento cria tensão política.
  - Recompensa base: 160 XP + 60 Soul Coin.

- **MQ7 - A Lição de Orven** (Vila 3)
  - Meta: aprender fusão básica de Soul Dust com o Velho Sábio Orven.
  - Desfechos:
    - Positivo: fusão estável desbloqueada cedo.
    - Neutro: fusão desbloqueada com custo maior.
    - Negativo: falha inicial gera cooldown narrativo até nova tentativa.
  - Recompensa base: 240 XP + 85 Soul Coin + desbloqueio do sistema de fusão.

- **MQ8 - Folego da Pedreira** (Vila 3)
  - Meta: purificar poço de Soul Dust contaminada.
  - Desfechos:
    - Positivo: área segura e bônus de coleta.
    - Neutro: risco residual permanece.
    - Negativo: contaminação amplia encontros hostis.
  - Recompensa base: 170 XP + 70 Soul Coin.

- **MQ9 - Juramento em Monte Clérigo** (Vila 4)
  - Meta: mediar disputa entre clero e caçadores de essência.
  - Desfechos:
    - Positivo: acordo de uso ético.
    - Neutro: trégua temporária.
    - Negativo: facções rompem cooperação.
  - Recompensa base: 210 XP + 95 Soul Coin.

- **MQ10 - Ecos da Vigília** (Vila 3)
  - Meta: conter surto em posto avançado fronteiriço.
  - Desfechos:
    - Positivo: fronteira estabilizada.
    - Neutro: estabilização parcial.
    - Negativo: reforços inimigos no entorno.
  - Recompensa base: 220 XP + 100 Soul Coin.

- **MQ11 - Pacto das Caravanas** (entre Vilas 2 e 4)
  - Meta: restabelecer rede de carroças e suprimentos.
  - Desfechos:
    - Positivo: transporte seguro com descontos locais.
    - Neutro: transporte funcional, sem bônus.
    - Negativo: rotas caras e esporádicas.
  - Recompensa base: 190 XP + 80 Soul Coin.

### 12.7 Teleporte Intermundos por Combinação (após 2 MQs do Arco 2)
- Após concluir **qualquer 2 MQs** entre MQ5-MQ11, um evento de fenda é disparado.
- O destino depende da combinação das duas MQs concluídas.
- Se o jogador ainda **não concluiu MQ7** antes do teleporte, o aprendizado de fusão é transferido para uma **MQ obrigatória de chegada** no mundo destino.

**Matriz Inicial de Combinações Prioritárias**
- MQ5 + MQ11 → **Mundo 2 / Região 1 (Neo-Tóquio)**.
- MQ6 + MQ9 → **Mundo 2 / Região 2 (Rede Corporativa)**.
- MQ5 + MQ9 → **Mundo 2 / Região 3 (Favela Digital)**.
- MQ7 + MQ8 → **Mundo 3 / Região 1 (Syn-Metropolis)**.
- MQ7 + MQ10 → **Mundo 3 / Região 2 (Aracnóide-Vivo)**.
- MQ8 + MQ10 → **Mundo 3 / Região 3 (Plataforma Orbital)**.

**Regra de Fallback**
- Combinações não mapeadas explicitamente:
  - Se ao menos 1 MQ tiver foco **fusão/arcano** (MQ7 ou MQ8) → Mundo 3.
  - Caso contrário → Mundo 2.

**MQ obrigatória pós-teleporte (fallback de fusão)**
- ID de sistema: **MQ-TP1 - Fundamentos da Fusão Dimensional**.
- Disparo: ocorre automaticamente ao chegar no mundo destino se MQ7 não tiver sido concluída.
- Regra: enquanto MQ-TP1 não for concluída, não é possível progredir no Mundo Teleportado.
- Recompensa base: 200 XP + 80 Soul Coin + desbloqueio formal do sistema de fusão.

### 12.8 Quests Secundárias Prioritárias
- **SQ1 - Caça das Areias**: capturar 3 criaturas de naturezas distintas.
- **SQ2 - Arquivo de Mystica**: registrar 5 criaturas no compêndio.
- **SQ3 - Juramento do Guardião**: vencer sequência de 3 combates.
- **SQ4 - Vozes Perdidas**: coletar itens narrativos nas Ruínas.
- **SQ5 - Rastro da Soul Dust**: realizar 2 capturas híbridas.

### 12.9 Dependências da Questline
- Arco 1: MQ1 → MQ2 → MQ3 → MQ4 (linear).
- Arco 2: MQ5-MQ11 (ordem livre).
- MQ7 é pré-requisito técnico para MQs da Vila 3 (MQ8 e MQ10).
- Marco de avanço 1: concluir 2 MQs do Arco 2 → ativa teleporte intermundos.
- Marco de avanço 2: concluir 5 MQs do Arco 2 → desbloqueia Arco 3 da Região 1.
- Exceção de progressão: se teleporte ocorrer antes de MQ7, MQ-TP1 torna-se obrigatória no mundo destino para garantir continuidade de sistemas.
- Arco 3: MQ12-MQ18 (ordem livre), com avanço por quantidade de runas/insígnias adquiridas.

### 12.9.1 Arco 3 - Quests Principais Abertas (MQ12-MQ18)
**Premissa do Arco 3**
- A partir do Arco 3, a **Main Quest do personagem** passa a ser a busca e união das Runas de Soul Dust especiais.
- Locais Sagrados são revelados por **Grifos Ancestrais** que falam em enigmas e testes simbólicos.
- Regra global de lore: **todas as regiões possuem runas** e uma região pode conter **mais de 1 runa**.
- Faixa recomendada: **nível 11 a 18**.

- **MQ12 - O Primeiro Cântico** (Templo da Antiguidade)
  - Meta: ativar o primeiro monólito sagrado e ouvir o enigma inicial do Grifo Guardião.
  - Desfechos:
    - Positivo: enigma resolvido com clareza; recebe pista completa de 2 runas regionais.
    - Neutro: pista parcial, exigindo investigação adicional.
    - Negativo: interpretação errada aumenta custo de ativação dos monólitos seguintes.
  - Recompensa base: 240 XP + 90 Soul Coin + 1 Insígnia Sagrada.

- **MQ13 - Asas sobre a Várzea** (Várzea dos Antepassados)
  - Meta: proteger altar rural e decifrar inscrições fragmentadas.
  - Desfechos:
    - Positivo: altar estabilizado, rota de runa segura.
    - Neutro: altar funcional por tempo limitado.
    - Negativo: altar instável gera encontros extras na área.
  - Recompensa base: 220 XP + 85 Soul Coin.

- **MQ14 - Juramento da Pedra Antiga** (Ruínas do Olho Celeste)
  - Meta: completar prova de memória rúnica proposta por um Grifo Escriba.
  - Desfechos:
    - Positivo: desbloqueia acesso direto a câmara de runa.
    - Neutro: acesso indireto por rota longa.
    - Negativo: prova falha e exige novo tributo de Soul Dust.
  - Recompensa base: 260 XP + 100 Soul Coin + Fragmento de Runa.

- **MQ15 - Duas Chaves, Uma Runa** (Torre do Clérigo)
  - Meta: obter duas chaves espirituais para abrir santuário secundário.
  - Desfechos:
    - Positivo: abertura completa do santuário e bônus de lore.
    - Neutro: abertura parcial com recompensa reduzida.
    - Negativo: ritual interrompido, aumentando hostilidade local.
  - Recompensa base: 250 XP + 95 Soul Coin.

- **MQ16 - Garras na Penumbra** (Covil da Fenda)
  - Meta: sobreviver ao teste de coragem do Grifo Noturno e recuperar selo de união.
  - Desfechos:
    - Positivo: selo íntegro e redução de custo em fusões rúnicas.
    - Neutro: selo parcial com efeito limitado.
    - Negativo: selo fraturado, exigindo reparo em MQ posterior.
  - Recompensa base: 300 XP + 120 Soul Coin + Selo de União.

- **MQ17 - Cartografia dos Sagrados** (entre Vilas 5 e 6)
  - Meta: mapear todos os Locais Sagrados ativos da região.
  - Desfechos:
    - Positivo: mapa completo e teleporte ritual otimizado.
    - Neutro: mapa incompleto com marcadores incertos.
    - Negativo: mapa comprometido por falsas marcas.
  - Recompensa base: 230 XP + 90 Soul Coin.

- **MQ18 - O Verbo da União** (Santuário Final Regional)
  - Meta: executar o rito de união parcial das runas regionais e concluir o arco.
  - Desfechos:
    - Positivo: união estável, abertura plena da Main Quest intermundos.
    - Neutro: união parcial com restrições temporárias.
    - Negativo: união incompleta; Main Quest avança com penalidade narrativa/tática.
  - Recompensa base: 360 XP + 150 Soul Coin + Marco da Main Quest Global.

### 12.9.2 Regras de avanço do Arco 3
- O jogador pode fazer MQ12-MQ18 na ordem desejada.
- Avanço de história do Arco 3 exige marcos:
  - **Marco A**: concluir 3 MQ do Arco 3 para habilitar ritos avançados.
  - **Marco B**: concluir 5 MQ do Arco 3 para habilitar MQ18.
- MQ18 encerra a Região 1 e deixa ativa a Main Quest global de runas para os demais mundos/regiões.

### 12.10 Recompensas e Economia (alvo inicial)
- Recompensa base de quest: XP + Soul Coin.
- Batalha NPC vencida: 12-30 Soul Coin.
- Batalha contra criatura vencida: 8-25 Soul Coin.
- MQ (Arco 1): 120-300 XP + 40-150 Soul Coin por etapa.
- MQ (Arco 2): 160-240 XP + 60-100 Soul Coin por etapa.
- MQ (Arco 3): 220-360 XP + 85-150 Soul Coin por etapa.
- SQ: 80-180 XP + 25-90 Soul Coin por etapa.
- Captura comum: 20-60 XP + 10-35 Soul Coin por sucesso.

### 12.11 Plano por Sprint (Mundo 1)
**Sprint W1-S1 (Fundação)**
- Fechar narrativa funcional de MQ1-MQ3.
- Travar regras de gate de área/tier.
- Saída: fluxo Tenya → Várzea → Ruínas validado.

**Sprint W1-S2 (Onboarding Completo)**
- Fechar MQ4 (Vila 4) e unlock do artefato de captura.
- Ajustar pacing de XP/Soul Coin até nível 5.
- Saída: onboarding completo da Região 1 com exploração aberta.

**Sprint W1-S3 (Arco 2 Não-Linear)**
- Implementar MQ5-MQ11 com finais Positivo/Neutro/Negativo.
- Implementar teleporte intermundos por combinação de 2 MQs.
- Saída: arco 2 funcional com progressão por marcos.

**Sprint W1-S4 (Arco 3 Sagrado)**
- Implementar MQ12-MQ18 com foco em Locais Sagrados e Grifos Ancestrais.
- Implementar sistema de enigma com múltiplos desfechos por MQ.
- Fechar transição para Main Quest global de Runas após MQ18.
- Saída: Região 1 encerrada com gancho intermundos consolidado.

### 12.12 Critérios de Pronto (DoD)
- [ ] As 6 vilas possuem entrada e estado de desbloqueio funcional.
- [ ] O jogador conclui MQ1-MQ4 sem hard-lock.
- [ ] As MQ do Arco 2 podem ser concluídas em ordem livre.
- [ ] Cada MQ do Arco 2 possui 3 desfechos (positivo, neutro, negativo).
- [ ] Teleporte intermundos dispara após 2 MQ do Arco 2 e respeita combinação.
- [ ] As MQ do Arco 3 podem ser concluídas em ordem livre com avanço por marcos.
- [ ] Cada MQ do Arco 3 possui 3 desfechos (positivo, neutro, negativo).
- [ ] Locais Sagrados e Grifos Ancestrais estão integrados à progressão de runas.
- [ ] MQ18 ativa formalmente a Main Quest global de busca das runas.
- [ ] Encontros respeitam tier do jogador e área atual.
- [ ] Progresso do mundo persiste entre sessões.

### 12.13 Checklist de Playtest
- [ ] Objetivo principal compreendido em até 5 minutos.
- [ ] Descoberta da natureza nativa ocorre sem confusão.
- [ ] Jogador alcança nível 5 antes da Vila 4 em ritmo rápido.
- [ ] Primeira captura ocorre na Vila 4 após fabricação do artefato Tier 1.
- [ ] Teleporte após 2 MQ do Arco 2 funciona sem quebrar estado da questline.
- [ ] Caminho recomendado por nível/tier orienta o jogador sem forçar ordem.
- [ ] Enigmas dos Grifos no Arco 3 têm leitura clara e múltiplas resoluções válidas.
- [ ] O jogador entende que cada região pode conter mais de 1 runa.

### 12.14 Riscos, Mitigações e Decisões Travadas
- **Risco**: excesso de combinação de MQ gerar teleporte imprevisível.
  - **Mitigação**: matriz inicial de combinações + regra fallback simples.
- **Risco**: liberdade de ordem quebrar coerência narrativa.
  - **Mitigação**: marcos de avanço por quantidade de MQ concluídas.
- **Risco**: finais negativos bloquearem progresso.
  - **Mitigação**: finais negativos mudam custo/dificuldade, mas não removem avanço de arco.
- **Risco**: enigmas sagrados ficarem obscuros demais.
  - **Mitigação**: pistas graduais em 3 camadas (direta, indireta, contextual).

**Decisões travadas**
- Arco 1 é linear; Arcos 2 e 3 são de ordem livre com avanço por marcos.
- Arco 2 terá 7 MQ (MQ5-MQ11).
- Teleporte intermundos acontece após 2 MQ do Arco 2, com destino por combinação.
- Arco 3 terá 7 MQ (MQ12-MQ18).
- A partir do Arco 3, a Main Quest global do jogo é a união das runas especiais de Soul Dust.
- Todas as regiões podem possuir mais de 1 runa.

---

**Data de Criação**: 7 de Abril, 2026
**Última Atualização**: 9 de Abril, 2026
**Status**: Em Desenvolvimento
**Versão**: 2.6 - Arco 3 Sagrado + Main Quest Global de Runas
