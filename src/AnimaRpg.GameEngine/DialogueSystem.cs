using AnimaRpg.GameSystems;
namespace AnimaRpg.GameEngine;

/// <summary>
/// A dialogue node in the conversation tree.
/// </summary>
public class DialogueNode
{
    public string Id { get; set; } = string.Empty;
    public string SpeakerName { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public List<DialogueChoice> Choices { get; } = new();
    public string? NextNodeId { get; set; } // For auto-advance
    public List<Condition> Conditions { get; } = new(); // Requirements to show this node
    public List<Action> Actions { get; } = new(); // Effects when node is shown
}

/// <summary>
/// A choice option in a dialogue node.
/// </summary>
public class DialogueChoice
{
    public string Text { get; set; } = string.Empty;
    public string? TargetNodeId { get; set; }
    public List<Condition> Conditions { get; } = new(); // Requirements to show this choice
    public List<Action> Actions { get; } = new(); // Effects when choice is selected
}

/// <summary>
/// A complete dialogue tree for an NPC or event.
/// </summary>
public class DialogueTree
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string StartNodeId { get; set; } = string.Empty;
    public Dictionary<string, DialogueNode> Nodes { get; } = new();

    public DialogueNode? GetNode(string nodeId)
    {
        return Nodes.TryGetValue(nodeId, out var node) ? node : null;
    }

    public DialogueNode GetStartNode()
    {
        return GetNode(StartNodeId) ?? throw new InvalidOperationException($"Start node '{StartNodeId}' not found");
    }
}

/// <summary>
/// Manages dialogue playback and state.
/// </summary>
public class DialogueSystem
{
    private DialogueTree? _currentDialogue;
    private DialogueNode? _currentNode;
    private readonly GameContext _context;

    public DialogueSystem(GameContext context)
    {
        _context = context;
    }

    public bool IsInDialogue => _currentDialogue != null && _currentNode != null;
    public DialogueNode? CurrentNode => _currentNode;
    public string? CurrentSpeaker => _currentNode?.SpeakerName;
    public string? CurrentText => _currentNode?.Text;

    /// <summary>
    /// Start a dialogue tree.
    /// </summary>
    public void StartDialogue(DialogueTree dialogue)
    {
        _currentDialogue = dialogue;
        var startNode = dialogue.GetStartNode();
        NavigateToNode(startNode);
    }

    /// <summary>
    /// Select a choice and continue dialogue.
    /// </summary>
    public void SelectChoice(int choiceIndex)
    {
        if (_currentNode == null || choiceIndex < 0 || choiceIndex >= _currentNode.Choices.Count)
            return;

        var choice = _currentNode.Choices[choiceIndex];
        
        // Check if choice conditions are met
        if (!choice.Conditions.All(c => c.Check(_context)))
            return;

        // Execute choice actions
        foreach (var action in choice.Actions)
            action.Execute(_context);

        // Navigate to target node
        if (choice.TargetNodeId != null)
        {
            var targetNode = _currentDialogue?.GetNode(choice.TargetNodeId);
            if (targetNode != null)
                NavigateToNode(targetNode);
        }
        else
        {
            EndDialogue();
        }
    }

    /// <summary>
    /// Continue to next node (for auto-advance dialogues).
    /// </summary>
    public void Continue()
    {
        if (_currentNode?.NextNodeId == null)
        {
            EndDialogue();
            return;
        }

        var nextNode = _currentDialogue?.GetNode(_currentNode.NextNodeId);
        if (nextNode != null)
            NavigateToNode(nextNode);
        else
            EndDialogue();
    }

    /// <summary>
    /// End the current dialogue.
    /// </summary>
    public void EndDialogue()
    {
        _currentDialogue = null;
        _currentNode = null;
    }

    private void NavigateToNode(DialogueNode node)
    {
        _currentNode = node;

        // Execute node actions
        foreach (var action in node.Actions)
            action.Execute(_context);
    }
}