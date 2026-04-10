# Soul Dust: Card Chronicles - Sistema de Cartas Adaptado

## 🎮 Visão Geral

Este projeto adapta o conceito de card game do draft "Prefacio" para um RPG isométrico exploratório. O jogador evolui através de níveis, desbloqueando tiers mais altos de cartas que funcionam como habilidades especiais em combate.

## ⚙️ Sistema de Cartas Adaptado

### Estrutura das Cartas-Runa

Cada carta possui:
- **Nome e Descrição**
- **Tier** (1-5, desbloqueado por level do jogador)
- **Atributos**: Força, Ataque, Defesa, Agilidade
- **Naturezas**: Até 2 tipos elementais (18 disponíveis)
- **Custo de Mana** e **Efeito Especial**

### Sistema de Naturezas (18 Tipos)

| Natureza | Vantagem Sobre | Descrição |
|----------|----------------|-----------|
| Fogo | Biológico, Gelo | Poder destrutivo |
| Água | Fogo, Terrestre | Adaptação fluida |
| Gelo | Água, Aéreo | Controle preciso |
| Metal | Biológico, Tóxico | Defesa sólida |
| Biológico | Elétrico, Mecânico | Evolução natural |
| Sombrio | Luz, Psíquico | Poderes ocultos |
| Luz | Sombrio, Fantasma | Energia pura |
| Arcano | Mecânico, Divino | Magia ancestral |
| Terrestre | Aéreo, Elétrico | Força da terra |
| Aéreo | Terrestre, Metal | Velocidade etérea |
| Elétrico | Água, Mecânico | Energia instantânea |
| Veneno | Biológico, Psíquico | Debuff progressivo |
| Psíquico | Sombrio, Fantasma | Controle mental |
| Rádio | Mecânico, Tóxico | Energia nuclear |
| Tóxico | Biológico, Divino | Corrupção |
| Divino | Sombrio, Arcano | Poder sagrado |
| Mecânico | Biológico, Aéreo | Tecnologia |
| Fantasma | Psíquico, Divino | Existência etérea |

### Sistema de Progressão

**Níveis do Jogador:**
- **Level 1-10**: Tier 1 (Cartas básicas)
- **Level 11-20**: Tier 2 (Cartas intermediárias)
- **Level 21-30**: Tier 3 (Cartas avançadas)
- **Level 31-40**: Tier 4 (Cartas raras)
- **Level 41+**: Tier 5 (Cartas lendárias)

**Deck do Jogador:**
- **Máximo equipado**: 9 cartas
- **Ativo em combate**: 6 cartas
- **Reserva**: 3 cartas para troca

## 🛠️ Scripts Implementados

### Core Scripts
- `ProgressionManager.cs` - Gerencia level, experiência e tiers
- `Card.cs` - ScriptableObject para cartas
- `NatureSystem.cs` - Sistema de vantagens entre naturezas

### Card System Scripts
- `DeckManager.cs` - Gerencia deck equipado, ativo e reserva
- `CardDatabase.cs` - Banco de dados de todas as cartas
- `CardCombat.cs` - Integração de cartas no sistema de combate

### Demo Scripts
- `CardDemo.cs` - Demonstração do sistema (anexar a um GameObject vazio)

## 🚀 Como Usar

### 1. Configuração Inicial

1. **Importe os scripts** para seu projeto Unity
2. **Crie ScriptableObjects** de cartas via `Assets > Create > Soul Dust > Card`
3. **Configure o CardDatabase** com todas as cartas disponíveis
4. **Anexe os Managers** a GameObjects na cena:
   - ProgressionManager
   - DeckManager
   - CardDatabase

### 2. Criando Cartas

1. **Clique direito** no Project window > `Create > Soul Dust > Card`
2. **Configure**:
   - Nome, descrição e artwork
   - Tier (1-5)
   - Atributos (Força, Ataque, Defesa, Agilidade)
   - Naturezas (até 2)
   - Custo de mana e efeito

### 3. Sistema de Combate

```csharp
// Exemplo de uso em combate
CardCombat combat = GetComponent<CardCombat>();

// Jogar uma carta
bool success = combat.PlayCard(selectedCard, targetEnemy);

// Trocar carta ativa por reserva
combat.SwapCard(activeCard, reserveCard);
```

### 4. Progressão do Jogador

```csharp
// Adicionar experiência
ProgressionManager.Instance.AddExperience(100);

// Verificar tier desbloqueado
bool tier3Unlocked = ProgressionManager.Instance.IsTierUnlocked(3);
```

## 🎯 Exemplos de Cartas por Mundo

### Medieval (Tier 1-3)
- **Cavaleiro Sagrado** (Luz, Divino) - Ataque poderoso com buffs defensivos
- **Mago das Sombras** (Arcano, Sombrio) - Controle mental e debuffs

### Moderno (Tier 2-4)
- **Ciborgue Hacker** (Mecânico, Elétrico) - Ataques elétricos e defesa cibernética
- **Executivo Sombrio** (Psíquico, Tóxico) - Debuffs mentais e corrupção

### Futurista (Tier 3-5)
- **Entidade Digital** (Elétrico, Psíquico) - Controle digital e energia pura
- **Guardião Quântico** (Rádio, Arcano) - Poderes transcendentais

## 🔧 Funcionalidades Planejadas

- [ ] **Coleção Visual**: Interface para ver todas as cartas coletadas
- [ ] **Deck Builder**: Sistema para montar decks customizados
- [ ] **Fusion System**: Combinar cartas para criar versões mais poderosas
- [ ] **Card Trading**: Sistema de troca entre jogadores
- [ ] **Achievements**: Conquistas por colecionar cartas raras

## 📊 Balanceamento

### Mana por Tier
- **Tier 1**: 5-10 mana
- **Tier 2**: 10-15 mana
- **Tier 3**: 15-20 mana
- **Tier 4**: 20-25 mana
- **Tier 5**: 25-30 mana

### Poder por Tier
- **Tier 1**: 20-40 poder total
- **Tier 2**: 40-60 poder total
- **Tier 3**: 60-80 poder total
- **Tier 4**: 80-100 poder total
- **Tier 5**: 100+ poder total

## 🎨 Adaptação do Draft Original

Este sistema adapta os conceitos do draft "Prefacio":

- **18 Naturezas** → Sistema de vantagens elementais
- **Tiers de Poder** → Progressão baseada em level do jogador
- **Deck Building** → Sistema equipado/ativo/reserva
- **Combate Estratégico** → Cartas como habilidades em turn-based combat
- **Coleção** → Sistema de descoberta e progressão

## 🐛 Debugging

### Comandos de Debug
- **Tecla 1**: Ganhar experiência
- **Tecla 2**: Adicionar carta demo ao deck
- **Tecla 3**: Mostrar estatísticas do deck

### Console Logs
O sistema loga todas as ações importantes no console do Unity para facilitar debugging.

---

**Versão**: 1.0 - Card RPG Integration
**Data**: Abril 2026
**Compatibilidade**: Unity 2023 LTS+