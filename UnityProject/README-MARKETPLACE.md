# 🏪 Sistema de Marketplace - Soul Dust

## 📖 Visão Geral

O **Sistema de Marketplace** oferece duas formas de comerciar cartas-runa:

1. **Marketplace Local**: Comprar de NPCs em cada mundo
2. **Marketplace Online**: Comprar/vender de outros jogadores globalmente

## 💰 Moeda e Sistema de Currency

### Essence Coins

- **Nome**: Essence Coins (ou Runas de Câmbio)
- **Símbolo**: ◊
- **Valor Inicial**: 1.000 moedas
- **Obtida**: Derrotar inimigos, completar quests, vender cartas

### Como Ganhar Moedas

| Ação | Recompensa |
|------|-----------|
| Vencer inimigo comum | 10-50 moedas |
| Vencer boss | 500-2000 moedas |
| Completar quest | 100-500 moedas |
| Vender carta duplicada | 25-500 moedas |
| Vender no marketplace | Preço definido pelo vendedor |

---

## 🏪 Marketplace Local (NPC Merchants)

### Tipos de NPCs

#### 1. **Mercador Ambulante**
```
- Tier de Cartas: 1-2
- Preço Range: 100-500 moedas
- Estoque: 3 de cada tipo
- Encontrados: Cidades principais
- Reabastecimento: A cada ciclo de jogo (in-game day)
```

#### 2. **Sábio das Runas** (Especialista)
```
- Tier de Cartas: 2-3
- Preço Range: 500-2.000 moedas
- Estoque: 2 de cada tipo
- Encontrados: Santuários e templos
- Reabastecimento: 2-3 dias
```

#### 3. **Guardião Antigo** (Raro)
```
- Tier de Cartas: 4-5 (Lendárias)
- Preço Range: 2.000-5.000 moedas
- Estoque: 1 de cada tipo
- Encontrados: Locais Sagrados
- Reabastecimento: Semanal
```

### Mecânica de Compra Local

```
1. Falar com NPC
2. Ver inventário disponível
3. Selecionar carta
4. Ver preço (fixo)
5. Confirmar compra
6. Moedas removidas → Carta adicionada ao inventário
```

### Mecânica de Venda Local

```
1. Falar com NPC
2. Ver opção "Vender"
3. Selecionar carta duplicada
4. Receber 25% do preço de compra em moedas
```

**Exemplo**:
- Compra uma carta por 100 moedas
- Vende para o NPC: recebe 25 moedas

---

## 🌐 Marketplace Online (Player-to-Player)

### Funcionalidades Principais

#### 1. **Listar Carta para Venda**

```csharp
OnlineMarketManager.Instance.ListCard(card, price);
```

**Requisitos**:
- Preço entre 50-10.000 moedas
- Máximo 20 listagens simultâneas por player
- Reputação ≥ 2 ⭐
- Carta será removida do inventário até ser vendida

#### 2. **Comprar do Marketplace**

```csharp
OnlineMarketManager.Instance.BuyCard(marketItem);
```

**Processo**:
- Buscar item no marketplace
- Confirmar compra
- 10% taxa (vai para servidor)
- 90% vai para o vendedor
- Carta adicionada ao inventário

#### 3. **Busca Avançada**

```csharp
// Buscar por tier, natureza e preço máximo
var results = OnlineMarketManager.Instance.SearchItems(
    tier: 3, 
    natureza: Natureza.Fogo,
    maxPrice: 1000
);
```

#### 4. **Negociação de Preço**

```csharp
OnlineMarketManager.Instance.MakeOffer(item, 900);
```

- Vendedor pode aceitar/rejeitar
- Sistema de contra-ofertas
- Implementação bidirecional de negociação

---

## 📊 Proteção contra Exploração

### Limites Implementados

| Limite | Valor | Razão |
|--------|-------|-------|
| Preço Mínimo | 50 moedas | Evitar abuso de itens grátis |
| Preço Máximo | 10.000 moedas | Evitar hiperinflação |
| Listagens por Player | 20 | Evitar flood de listings |
| Transações/dia | 50 | Anti-botting |
| Validade de Listagem | 30 dias | Auto-remoção após expiração |
| Taxa de Transação | 10% | Drenagem de moedas |

### Sistema de Reputação

**Escala**: 1-5 ⭐ (estrelas)

**Como Afeta**:
- **5 ⭐**: Acesso total, ícone especial
- **4 ⭐**: Acesso normal
- **3 ⭐**: Acesso normal (observado)
- **2 ⭐**: Acesso normal (warning)
- **<2 ⭐**: Proibido de vender

**Como Ganhar/Perder Reputação**:

| Ação | Impacto |
|------|--------|
| Venda bem-sucedida | +1 ⭐ |
| 5+ vendas em 7 dias | Bônus: +10% preço |
| Reclamação de fraude | -2 ⭐ |
| Transação cancelada | -1 ⭐ |

---

## 💳 Taxa de Transação

### Cálculo

```
Taxa = Preço × 0.10 (10%)

Exemplo:
- Preço: 1.000 moedas
- Taxa: 100 moedas
- Ganho Vendedor: 900 moedas
- Ganho Sistema: 100 moedas
```

### Drenagem de Moedas

A taxa de 10% ajuda a controlar inflação:
- A cada venda, 10% sai do ecossistema
- NPCs também drenam moedas (comprar cartas)
- Equilibra ganho por combate

---

## 🎮 Fluxo de Uso Completo

### Cenário 1: Comprar do NPC

```
1. Explorar cidade → Encontrar Mercador
2. Falar com NPC → Abrir menu de venda
3. Ver cards disponíveis + preços
4. Selecionar card (ex: 100 moedas)
5. Confirmar
6. Moedas removidas → Card adicionado
```

### Cenário 2: Vender Online

```
1. Abrir Marketplace Online
2. Selecionar "Vender"
3. Escolher carta duplicada
4. Definir preço (50-10.000)
5. Confirmar listagem
6. Card removido do inventário
7. Aguardar comprador
8. Ao vender: 90% em moedas + feedback
```

### Cenário 3: Comprar Online

```
1. Abrir Marketplace Online
2. Buscar cards (filtrar por tier/natureza/preço)
3. Ver reputação do vendedor ⭐
4. Confirmar compra
5. Moedas removidas (incluindo taxa)
6. Card adicionado ao inventário
7. Feedback positivo para vendedor
```

---

## 📈 Balanceamento Econômico

### Fonte de Moedas

- Combate: 10-50 por inimigo
- Quests: 100-500 por quest
- Dropss: Ocasional

**Total/hora (estimado)**: 500-1.500 moedas

### Sink de Moedas

- Compras NPC: 100-5.000 por card
- Taxa Online: 10% por venda
- Materiais/Upgrades: 50-500

**Total/hora (estimado)**: 100-2.000 moedas

### Dinâmica

- Novo player: Aprende a ganhar moedas
- Mid-game: Compra cards do NPC
- Late-game: Usa marketplace para otimizar deck

---

## 🐛 Debug & Testes

### Scripts Importantes

- **`Currency.cs`**: Gerencia moedas do jogador
- **`MarketItem.cs`**: Dados de cada item no marketplace
- **`NPCMarket.cs`**: Implementação de NPC merchant
- **`OnlineMarketManager.cs`**: Marketplace online global
- **`MarketDemo.cs`**: Demonstração e testes

### Comando de Debug (MarketDemo.cs)

```
Pressione M: Mostrar Marketplace Local
Pressione O: Mostrar Marketplace Online
Pressione C: Demonstrar Sistema de Moeda
```

### Console Logs

```
"[Mercador Ambulante] Inventário inicializado com X tipos de cartas"
"Comprada carta [Nome] de [NPC] por X moedas"
"Vendida carta [Nome] para [NPC] por X moedas"
"Carta [Nome] listada por X moedas"
"Comprada carta [Nome] de [PlayerId] por X moedas"
```

---

## 📋 Checklist de Implementação

- [x] Sistema de moeda (Currency.cs)
- [x] Estrutura de item de marketplace (MarketItem.cs)
- [x] Marketplace local com NPCs (NPCMarket.cs)
- [x] Marketplace online player-to-player (OnlineMarketManager.cs)
- [x] Sistema de reputação
- [x] Proteção contra exploração
- [x] Demo e testes (MarketDemo.cs)
- [ ] UI para marketplace (TODO)
- [ ] Integração com SaveSystem
- [ ] Multiplayer networking (se aplicável)

---

**Versão**: 1.0
**Data**: Abril 2026
**Status**: Prototipado e Pronto para Testes
**Próximas Features**: UI refinada, Negociação bidirecional, Analytics económicas