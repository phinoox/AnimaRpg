# AnimaRpg User Guide

## Getting Started

Welcome to AnimaRpg, a 2D RPG maker tool for Linux built with MonoGame and C#.

### System Requirements

- Linux (tested on Ubuntu/Fedora)
- .NET 10.0 Runtime
- 2GB RAM minimum
- Graphics card with OpenGL support

### Installation

1. Download the latest release
2. Extract to a directory of your choice
3. Run `AnimaRpg.Editor.Exe` to launch the editor

## Creating Your First Game

### 1. New Project

1. Launch AnimaRpg Editor
2. File → New Project
3. Enter project name and location
4. Click Create

### 2. Creating Characters

Characters are the hearts of your RPG. Users create custom characters by inheriting from the `Character` base class.

**Example:**
```csharp
public class HeroCharacter : Character
{
    public HeroCharacter()
    {
        Name = "Hero";
        MaxHealth = 150;
        Attack = 15;
        Defense = 8;
    }

    public override void OnLevelUp()
    {
        MaxHealth += 10;
        Attack += 2;
    }
}
```

### 3. Creating Items

Items can be weapons, armor, or consumables.

**Example:**
```csharp
public class HealthPotion : InventoryItem
{
    public HealthPotion()
    {
        Name = "Health Potion";
        Description = "Restores 50 HP";
        Value = 25;
    }

    public override void OnUse(Character user)
    {
        user.Heal(50);
    }
}
```

### 4. Creating Quests

Quests guide players through your story.

**Example:**
```csharp
public class DefeatWolvesQuest : Quest
{
    public DefeatWolvesQuest()
    {
        Name = "Defeat the Forest Wolves";
        Description = "The village is under attack.";
        
        Objectives.Add(new QuestObjective
        {
            Id = "kill_wolves",
            Description = "Defeat forest wolves",
            TargetProgress = 5
        });
    }
}
```

### 5. Creating Dialogues

Dialogues bring your NPCs to life with branching conversations.

Use the Dialogue Editor to:
- Create dialogue nodes
- Add choices and branches
- Set conditions and effects

### 6. Building Maps

Maps are where players explore your world.

1. Open Map Editor
2. Paint tiles (ground, walls, decorations)
3. Place NPCs and events
4. Set spawn points

## Publishing Your Game

### Export

1. File → Export Game
2. Choose export location
3. Enter game name
4. Click Export

The export includes:
- All assets and data
- Compiled user scripts
- Launch scripts for Linux and Windows
- README with instructions

### Distribution

1. Create ZIP archive of exported folder
2. Upload to your distribution platform
3. Share with players!

## Scripting API

### Character Class

Users inherit from `Character` to create custom characters:

- `OnLevelUp()` — Called when character levels up
- `OnCombatStart()` — Called when combat begins
- `OnCombatEnd()` — Called when combat ends
- `ModifyIncomingDamage(int)` — Modify damage taken
- `ModifyOutgoingDamage(int)` — Modify damage dealt

### InventoryItem Class

Users inherit from `InventoryItem` to create custom items:

- `OnUse(Character)` — Called when item is used
- `OnEquip(Character)` — Called when item is equipped
- `OnUnequip(Character)` — Called when item is unequipped
- `GetStatModifiers()` — Return stat bonuses

### Quest Class

Users inherit from `Quest` to create custom quests:

- `OnStart()` — Called when quest begins
- `OnObjectiveUpdate()` — Called when objective progress changes
- `OnComplete()` — Called when quest is completed
- `OnFail()` — Called when quest fails

## Combat System

AnimaRpg uses FF-style turn-based combat:

- **Turn Order** — Based on character Speed stat
- **Actions** — Attack, Skill, Item, Flee
- **Victory** — Defeat all enemies
- **Defeat** — All party members fall
- **Flee** — 50% chance to escape

## Tips & Best Practices

1. **Start Simple** — Begin with a small project to learn the tools
2. **Test Early** — Playtest frequently to catch issues
3. **Use Version Control** — Keep backups of your project
4. **Balance Stats** — Make combat challenging but fair
5. **Write Good Dialogue** — Give NPCs distinct voices

## Getting Help

- **Documentation** — Check the docs/ folder
- **Issues** — Report bugs on the project repository
- **Community** — Join discussions with other RPG makers

## Next Steps

Once you've mastered the basics:

1. Create a complete short game
2. Learn advanced scripting techniques
3. Design complex quest chains
4. Build polished combat encounters
5. Share your games with the community!

---

**Happy gaming!** 🎮