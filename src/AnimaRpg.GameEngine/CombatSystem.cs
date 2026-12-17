using AnimaRpg.GameSystems;
namespace AnimaRpg.GameEngine;

/// <summary>
/// Turn-based combat system with FF-style party vs enemies.
/// </summary>
public class CombatSystem
{
    public List<Character> PlayerParty { get; } = new();
    public List<Character> Enemies { get; } = new();
    public CombatState State { get; private set; } = CombatState.NotStarted;
    public int TurnCount { get; private set; }
    public Character? CurrentTurnCharacter { get; private set; }

    /// <summary>
    /// Start a combat encounter.
    /// </summary>
    public void StartCombat(List<Character> party, List<Character> enemies)
    {
        PlayerParty.Clear();
        Enemies.Clear();
        PlayerParty.AddRange(party);
        Enemies.AddRange(enemies);
        TurnCount = 0;
        State = CombatState.Starting;

        // Call combat start hooks
        foreach (var character in PlayerParty.Concat(Enemies))
            character.OnCombatStart();

        // Initialize turn order based on speed
        SortTurnOrder();
        NextTurn();
    }

    /// <summary>
    /// Execute a character's action.
    /// </summary>
    public void ExecuteAction(Character attacker, CombatAction action)
    {
        if (State != CombatState.InProgress)
            return;

        switch (action.Type)
        {
            case ActionType.Attack:
                ExecuteAttack(attacker, action.Target);
                break;
            case ActionType.Skill:
                ExecuteSkill(attacker, action.Skill, action.Target);
                break;
            case ActionType.Item:
                ExecuteItem(attacker, action.Item);
                break;
            case ActionType.Flee:
                ExecuteFlee();
                break;
        }

        CheckCombatEnd();
        
        if (State == CombatState.InProgress)
            NextTurn();
    }

    private void ExecuteAttack(Character attacker, Character? target)
    {
        if (target == null || !target.IsAlive) return;

        int damage = Math.Max(1, attacker.Attack - target.Defense);
        damage = attacker.ModifyOutgoingDamage(damage);
        target.TakeDamage(damage);
    }

    private void ExecuteSkill(Character attacker, Skill? skill, Character? target)
    {
        // Skills will be implemented later
        if (target == null || !target.IsAlive) return;
        
        int damage = skill?.Power ?? 0;
        damage = attacker.ModifyOutgoingDamage(damage);
        target.TakeDamage(damage);
    }

    private void ExecuteItem(Character user, InventoryItem? item)
    {
        item?.OnUse(user);
    }

    private void ExecuteFlee()
    {
        // 50% chance to flee successfully
        if (Random.Shared.Next(2) == 0)
        {
            State = CombatState.Fled;
        }
    }

    private void SortTurnOrder()
    {
        var allCharacters = PlayerParty.Concat(Enemies)
            .Where(c => c.IsAlive)
            .OrderByDescending(c => c.Speed)
            .ToList();

        _turnOrder.Clear();
        _turnOrder.AddRange(allCharacters);
        _currentTurnIndex = 0;
    }

    private void NextTurn()
    {
        if (_turnOrder.Count == 0) return;

        CurrentTurnCharacter = _turnOrder[_currentTurnIndex];
        _currentTurnIndex = (_currentTurnIndex + 1) % _turnOrder.Count;
        
        if (_currentTurnIndex == 0)
            TurnCount++;

        State = CombatState.InProgress;
    }

    private void CheckCombatEnd()
    {
        bool playersAlive = PlayerParty.Any(c => c.IsAlive);
        bool enemiesAlive = Enemies.Any(c => c.IsAlive);

        if (!enemiesAlive)
        {
            State = CombatState.Victory;
            OnCombatEnd();
        }
        else if (!playersAlive)
        {
            State = CombatState.Defeat;
            OnCombatEnd();
        }
    }

    private void OnCombatEnd()
    {
        foreach (var character in PlayerParty.Concat(Enemies))
            character.OnCombatEnd();
    }

    private readonly List<Character> _turnOrder = new();
    private int _currentTurnIndex;
}

public enum CombatState
{
    NotStarted,
    Starting,
    InProgress,
    Victory,
    Defeat,
    Fled
}

public class CombatAction
{
    public ActionType Type { get; set; }
    public Character? Target { get; set; }
    public Skill? Skill { get; set; }
    public InventoryItem? Item { get; set; }
}

public enum ActionType
{
    Attack,
    Skill,
    Item,
    Flee
}

/// <summary>
/// A combat skill/ability.
/// </summary>
public class Skill
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int MpCost { get; set; }
    public int Power { get; set; }
    public SkillTarget Targeting { get; set; } = SkillTarget.SingleEnemy;
}

public enum SkillTarget
{
    SingleEnemy,
    AllEnemies,
    SingleAlly,
    AllAllies,
    Self
}