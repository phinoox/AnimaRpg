using AnimaRpg.GameSystems;
using AnimaRpg.BaseSystems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AnimaRpg.GameEngine;

/// <summary>
/// Combat scene for turn-based battles.
/// </summary>
public class CombatScene : Scene
{
    private readonly CombatSystem _combat;
    private readonly InputSystem _input = new();
    private int _selectedActionIndex;
    private CombatActionType _selectedAction = CombatActionType.Attack;

    public CombatScene(List<Character> party, List<Character> enemies)
    {
        _combat = new CombatSystem();
        _combat.StartCombat(party, enemies);
    }

    protected override void OnLoad()
    {
        // Load combat UI textures in real implementation
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        _input.Update();

        // Simple action selection for now
        if (_input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.Up))
        {
            _selectedActionIndex = Math.Max(0, _selectedActionIndex - 1);
        }
        if (_input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.Down))
        {
            _selectedActionIndex = Math.Min(3, _selectedActionIndex + 1);
        }
        if (_input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.Enter) ||
            _input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.Space))
        {
            ConfirmAction();
        }
    }

    private void ConfirmAction()
    {
        var attacker = _combat.CurrentTurnCharacter;
        if (attacker == null) return;

        var action = new CombatAction { Type = MapActionType(_selectedAction) };

        // For attack, target first enemy
        if (action.Type == ActionType.Attack)
        {
            action.Target = _combat.Enemies.FirstOrDefault(e => e.IsAlive);
        }

        _combat.ExecuteAction(attacker, action);
    }

    private static ActionType MapActionType(CombatActionType type) => type switch
    {
        CombatActionType.Attack => ActionType.Attack,
        CombatActionType.Skill => ActionType.Skill,
        CombatActionType.Item => ActionType.Item,
        CombatActionType.Flee => ActionType.Flee,
        _ => ActionType.Attack
    };

    protected override void OnDraw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Draw combat UI - for now just text placeholders
        // In real implementation: character sprites, HP bars, action menu
        
        string statusText = $"Turn {_combat.TurnCount} - {GetCombatStateText()}";
        // Would draw with SpriteFont in real implementation
    }

    private string GetCombatStateText()
    {
        return _combat.State switch
        {
            CombatState.InProgress => $"{_combat.CurrentTurnCharacter?.Name}'s turn",
            CombatState.Victory => "Victory!",
            CombatState.Defeat => "Defeat...",
            CombatState.Fled => "Escaped!",
            _ => "Combat"
        };
    }

    private enum CombatActionType
    {
        Attack,
        Skill,
        Item,
        Flee
    }
}