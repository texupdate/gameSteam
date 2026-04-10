# 🎮 Soul Dust - Projeto Unity 2023

Projeto completo de RPG isométrico 2D turn-based com sistema de runas mágicas.

## 📋 Conteúdo Criado

### Documentação
- ✅ [GDD.md](../GDD.md) - Game Design Document completo (16 seções)

### Estrutura do Projeto
```
Assets/
├── Scripts/ (20+ arquivos C#)
├── Prefabs/
├── Art/Sprites/
├── Audio/
├── Data/
└── Resources/Saves/
```

### Scripts Implementados (20 arquivos)

#### 🔧 Core Systems
- `GameManager.cs` - Gerenciador principal do jogo
- `EventManager.cs` - Sistema de eventos (Observer Pattern)
- `SaveSystem.cs` - Sistema de save/load

#### 📷 Camera & Input
- `IsometricCamera.cs` - Câmera isométrica com follow suave
- `PlayerController.cs` - Controle do jogador e entrada

#### 🎮 Combat System
- `CombatManager.cs` - Gerenciador turn-based
- `CombatUnit.cs` - Unidade base (Jogador/Inimigo)
- `Enemy.cs` - IA do inimigo
- `Spell.cs` / `SpellManager.cs` - Sistema de magia

#### 🎒 Player Systems
- `PlayerInventory.cs` - Gerenciamento de inventário
- `PlayerStats.cs` - Atributos do jogador

#### 🔮 Runa & Magic Systems
- `RunaManager.cs` - 9 runas do jogo (todas inicializadas!)
- `Card.cs` / `CardCollection.cs` - Sistema de cartas

#### 🌍 World Systems
- `Portal.cs` - Conexão entre mundos
- `SacredPlace.cs` - Locais sagrados de revelação de runas
- `NPC.cs` - Sistema base de NPCs

#### 🖼️ UI & Utilities
- `UIManager.cs` - Gerenciador de interface
- `Constants.cs` - Constantes globais
- `IsometricConverter.cs` - Conversões de coordenadas isométricas

---

## 🚀 Como Usar

### 1. Setup Inicial no Unity 2023

1. **Criar novo projeto**
   - Abra Unity 2023 LTS
   - New Project → 2D (Built-in Render Pipeline)
   - Nome: "SoulDust"

2. **Copiar os scripts**
   - Copie a pasta `Assets/Scripts` para o projeto Unity
   - Copie outras pastas (`Prefabs`, `Art`, `Data`, etc)

3. **Instalar dependências (se necessário)**
   - TextMeshPro (geralmente já incluído)
   - NewInput System (opcional, para inputs modernos)

### 2. Criar a Cena Inicial

```
Hierarchy:
├── GameManager (vazio)
│   ├── Scripts de GameManager, SaveSystem, EventManager
├── Camera
│   ├── IsometricCamera script
├── Player
│   ├── PlayerController script
│   ├── PlayerInventory script
│   ├── SpriteRenderer (temporário)
│   ├── Rigidbody2D
│   └── Collider2D
├── Canvas (para UI)
│   ├── UIManager script
│   ├── Health Text
│   ├── Mana Text
│   └── Level Text
```

### 3. Tags e Layers Necessários

**Tags:**
- `Player`
- `Enemy`
- `NPC`
- `Portal`
- `SacredPlace`

**Layers:**
- `Player` (7)
- `Enemy` (8)
- `Obstacle` (9)

### 4. Configurar Prefabs Básicos

**Player Prefab:**
```
Player
├── SpriteRenderer (sprite do jogador)
├── Rigidbody2D (Body Type: Dynamic, Gravity: 0)
├── CircleCollider2D
├── PlayerController script
├── PlayerInventory script
└── Animator (opcional)
```

**Enemy Prefab:**
```
Enemy
├── SpriteRenderer (sprite inimigo)
├── Rigidbody2D
├── CircleCollider2D
├── Enemy script
└── CombatUnit
```

### 5. Primeiro Scene Script

Crie um arquivo `Assets/Scripts/Bootstrap.cs`:

```csharp
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    private void Start()
    {
        // Criar managers (se não usar singletons prefab)
        if (GameManager.Instance == null)
        {
            var gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }

        if (EventManager.Instance == null)
        {
            var em = new GameObject("EventManager");
            em.AddComponent<EventManager>();
        }

        if (RunaManager.Instance == null)
        {
            var rm = new GameObject("RunaManager");
            rm.AddComponent<RunaManager>();
        }

        Debug.Log("Jogo iniciado!");
    }
}
```

---

## 📝 Checklist de Desenvolvimento

### Fase 1: Setup (ATUAL)
- [x] GDD criado
- [x] Scripts core implementados
- [x] Estrutura de pastas criada
- [ ] **Próximo**: Criar primeiros prefabs no Unity

### Fase 2: Prototipo de Movimento
- [ ] Cena base configurada
- [ ] Câmera isométrica funcionando
- [ ] Movimento do jogador funcionando
- [ ] Sistema de colisão

### Fase 3: Combate
- [ ] Cena de combate
- [ ] UI de combate
- [ ] Inimigos testáveis
- [ ] Sistema de turnos

### Fase 4: Runas e Magia
- [ ] Sistema de cartas funcional
- [ ] NPCs podem revelar runas
- [ ] Locais sagrados funcionando
- [ ] Feitiços funcionando

### Fase 5+
- [ ] Múltiplos mundos
- [ ] Side-quests
- [ ] Boss fights
- [ ] Polish e release

---

## 🎨 Estilo Visual e Tone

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

## 🐛 Debugging

### Console Commands (adicionar depois)
```csharp
// Command para revelar todas as runas
RevealAllRunas()

// Command para dar itens
GiveItem(itemName, quantity)

// Command para teleportar
TeleportTo(x, y, world)
```

### Logs Importantes
- GameManager: "Mundo alterado para..."
- RunaManager: "Runa descoberta..."
- CombatManager: "Combate iniciado/terminado"
- SaveSystem: "Game salvo/carregado"

---

## ⚙️ Configurações Importantes (em Constants.cs)

```csharp
// Tela
SCREEN_WIDTH = 1920
SCREEN_HEIGHT = 1080

// Tiles
TILE_WIDTH = 64
TILE_HEIGHT = 32

// Velocidade
PLAYER_SPEED = 5
CAMERA_FOLLOW_SPEED = 5
```

---

## 📖 Documentação Completa

Veja [GDD.md](../GDD.md) para:
- ✅ História completa dos 3 mundos
- ✅ Descrição detalhada das 9 runas
- ✅ Mecânicas de jogo
- ✅ NPCs principais
- ✅ Cronograma de 20 semanas
- ✅ Muito mais!

---

## 🎯 Próximo Passo

1. **Abra Unity 2023**
2. **Crie novo projeto 2D**
3. **Copie a pasta `Assets`** para o projeto
4. **Siga o guia de setup acima**
5. **Teste movimento básico e câmera**

---

**Última Atualização**: 7 de Abril, 2026
**Status**: Pronto para desenvolvimento no Unity 2023
**Scripts**: 20+ arquivos implementados
