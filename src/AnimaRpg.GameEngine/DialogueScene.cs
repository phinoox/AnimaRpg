using AnimaRpg.GameSystems;
using AnimaRpg.BaseSystems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AnimaRpg.GameEngine;

/// <summary>
/// Scene for displaying dialogue conversations.
/// </summary>
public class DialogueScene : Scene
{
    private readonly DialogueSystem _dialogueSystem;
    private readonly InputSystem _input = new();
    private int _selectedChoiceIndex;

    public DialogueScene(DialogueTree dialogue)
    {
        var context = new GameContext();
        _dialogueSystem = new DialogueSystem(context);
        _dialogueSystem.StartDialogue(dialogue);
    }

    protected override void OnLoad()
    {
        // Load portrait textures, fonts, etc.
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        _input.Update();

        if (!_dialogueSystem.IsInDialogue)
            return;

        var currentNode = _dialogueSystem.CurrentNode;
        if (currentNode == null)
            return;

        // Handle choices
        if (currentNode.Choices.Count > 0)
        {
            if (_input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.Up))
            {
                _selectedChoiceIndex = Math.Max(0, _selectedChoiceIndex - 1);
            }
            if (_input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.Down))
            {
                _selectedChoiceIndex = Math.Min(currentNode.Choices.Count - 1, _selectedChoiceIndex + 1);
            }
            if (_input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.Enter) ||
                _input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.Space))
            {
                _dialogueSystem.SelectChoice(_selectedChoiceIndex);
                _selectedChoiceIndex = 0;
            }
        }
        else
        {
            // Auto-advance or press to continue
            if (_input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.Enter) ||
                _input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.Space))
            {
                _dialogueSystem.Continue();
            }
        }
    }

    protected override void OnDraw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // In real implementation: draw text box, speaker portrait, choices
        // For now, this is a placeholder
    }
}

/// <summary>
/// Example dialogue for testing.
/// </summary>
public static class SampleDialogues
{
    public static DialogueTree CreateElderDialogue()
    {
        var dialogue = new DialogueTree
        {
            Id = "elder_dialogue",
            Name = "Elder's Quest",
            StartNodeId = "start"
        };

        dialogue.Nodes["start"] = new DialogueNode
        {
            Id = "start",
            SpeakerName = "Elder",
            Text = "Welcome, traveler. Our village is in danger from monsters in the nearby forest.",
            NextNodeId = "question"
        };

        dialogue.Nodes["question"] = new DialogueNode
        {
            Id = "question",
            SpeakerName = "Elder",
            Text = "Will you help us defeat the monsters?",
            Choices =
            {
                new DialogueChoice { Text = "I will help!", TargetNodeId = "accept" },
                new DialogueChoice { Text = "Maybe later.", TargetNodeId = "decline" }
            }
        };

        dialogue.Nodes["accept"] = new DialogueNode
        {
            Id = "accept",
            SpeakerName = "Elder",
            Text = "Thank you, brave hero! Please defeat 5 forest wolves.",
            Actions =
            {
                // Would start a quest here
            }
        };

        dialogue.Nodes["decline"] = new DialogueNode
        {
            Id = "decline",
            SpeakerName = "Elder",
            Text = "I understand. Return when you change your mind.",
        };

        return dialogue;
    }
}