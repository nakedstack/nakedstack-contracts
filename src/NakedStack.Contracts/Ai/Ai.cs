using NakedStack.Contracts.Chat;
using NakedStack.Contracts.Pages;

namespace NakedStack.Contracts.Ai;

/// <summary>Azioni AI disponibili sul pannello della pagina.</summary>
public static class AiActions
{
    public const string Chat = "chat";
    public const string Generate = "generate";
    public const string Append = "append";
    public const string Rewrite = "rewrite";
    public const string RewriteSelection = "rewrite_selection";

    /// <summary>JEV decide l'azione piu adatta (chat, generate, append, rewrite) in base alla richiesta.</summary>
    public const string Auto = "auto";
}

/// <summary>Tipo di operazione sui blocchi richiesta dall'AI.</summary>
public static class AiBlockOpTypes
{
    public const string Append = "append";
    public const string ReplaceAll = "replace_all";
    public const string InsertAfter = "insert_after";
}

/// <summary>Blocco proposto dall'AI, senza id.</summary>
public sealed class BlockDraft
{
    public string Type { get; set; } = BlockTypes.Paragraph;
    public BlockContent Content { get; set; } = new();

    /// <summary>Testo semplice del blocco, derivato da content.rich_text lato server.</summary>
    public string Text { get; set; } = string.Empty;
}

/// <summary>Operazione sui blocchi proposta dall'AI.</summary>
public sealed class AiBlockOp
{
    public string Type { get; set; } = AiBlockOpTypes.Append;
    public List<BlockDraft> Blocks { get; set; } = new();
    public string? AfterId { get; set; }
}

/// <summary>Voce dell'anteprima delle modifiche proposte dall'AI.</summary>
public sealed class AiPreviewItem
{
    public string Type { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}

/// <summary>Anteprima pronta alla UI delle operazioni proposte dall'AI.</summary>
public sealed class AiPreview
{
    public string Label { get; set; } = string.Empty;
    public List<AiPreviewItem> Items { get; set; } = new();
}

/// <summary>Risposta di POST /api/pages/{id}/ai.</summary>
public sealed class AiPageResponse
{
    public string Reply { get; set; } = string.Empty;
    public List<AiBlockOp> BlockOps { get; set; } = new();
    public bool HasBlockChanges { get; set; }
    public string? InlineResult { get; set; }

    /// <summary>Anteprima delle modifiche, presente solo quando ci sono operazioni sui blocchi.</summary>
    public AiPreview? Preview { get; set; }

    /// <summary>Azione effettivamente eseguita (valorizzata quando la richiesta usa action "auto").</summary>
    public string? DecidedAction { get; set; }
}

/// <summary>Payload di POST /api/pages/{id}/ai.</summary>
public sealed class PageAiRequest
{
    public string Message { get; set; } = string.Empty;
    public string Action { get; set; } = AiActions.Chat;
    public List<ChatEntry> History { get; set; } = new();
    public string Language { get; set; } = "it";
    public string DetailLevel { get; set; } = "base";
}

