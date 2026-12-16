using NakedStack.Contracts.Rag;
using NakedStack.Contracts.Rendering;

namespace NakedStack.Contracts.Chat;

/// <summary>Messaggio della cronologia chat.</summary>
public sealed class ChatEntry
{
    public string Role { get; set; } = "user";
    public string Content { get; set; } = string.Empty;
}

/// <summary>Payload di POST /api/pages/{id}/chat.</summary>
public sealed class PageChatRequest
{
    public string Message { get; set; } = string.Empty;
    public List<ChatEntry> History { get; set; } = new();
    public string Language { get; set; } = "it";
    public string DetailLevel { get; set; } = "base";
    public string? PageTitle { get; set; }
}

/// <summary>Risposta di POST /api/pages/{id}/chat.</summary>
public sealed class PageChatResponse
{
    public string Reply { get; set; } = string.Empty;

    /// <summary>Risposta gia interpretata in nodi di rendering.</summary>
    public List<RenderNode> ReplyBlocks { get; set; } = new();

    /// <summary>Passaggi di conoscenza recuperati dalla memoria vettoriale e usati come contesto.</summary>
    public List<RagChunk> Sources { get; set; } = new();
}

/// <summary>Payload di POST /api/chat.</summary>
public sealed class ChatRequest
{
    public List<ChatEntry> History { get; set; } = new();
    public string Question { get; set; } = string.Empty;
    public string Language { get; set; } = "it";
    public string DetailLevel { get; set; } = "base";
    public string? Context { get; set; }
}

/// <summary>Risposta di POST /api/chat.</summary>
public sealed class ChatResponse
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;

    /// <summary>Risposta gia interpretata in nodi di rendering.</summary>
    public List<RenderNode> AnswerBlocks { get; set; } = new();

    /// <summary>Passaggi di conoscenza recuperati dalla memoria vettoriale e usati come contesto.</summary>
    public List<RagChunk> Sources { get; set; } = new();
}
