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

    /// <summary>JEV decide l'azione piu adatta (chat, generate, append, rewrite) e la collocazione del contenuto.</summary>
    public const string Auto = "auto";
}

/// <summary>Azioni di integrazione del nuovo contenuto rispetto a una pagina genitore.</summary>
public static class IntegrationActions
{
    public const string ExpandExisting = "expand_existing";
    public const string AppendParent = "append_parent";
    public const string ChildPage = "child_page";
    public const string SeparatePage = "separate_page";
    public const string AnswerOnly = "answer_only";

    public static readonly IReadOnlySet<string> All = new HashSet<string>
    {
        ExpandExisting, AppendParent, ChildPage, SeparatePage, AnswerOnly,
    };
}

/// <summary>Decisione presa da JEV sull'operazione AI da eseguire.</summary>
public sealed class AiDecision
{
    /// <summary>Azione scelta: chat, append, rewrite o generate.</summary>
    public string Action { get; set; } = AiActions.Chat;

    /// <summary>Azione di integrazione scelta da JEV: expand_existing, append_parent, child_page, separate_page, answer_only.</summary>
    public string? IntegrationAction { get; set; }

    /// <summary>Titolo della nuova pagina da creare (solo per generate con nuova pagina).</summary>
    public string? NewPageTitle { get; set; }

    /// <summary>Pagina genitore della nuova pagina (null = radice).</summary>
    public string? ParentPageId { get; set; }

    /// <summary>Titolo della pagina genitore, per la UI.</summary>
    public string? ParentPageTitle { get; set; }

    /// <summary>Spiegazione breve della scelta.</summary>
    public string? Reason { get; set; }
}

/// <summary>Tipo di operazione sui blocchi richiesta dall'AI.</summary>
public static class AiBlockOpTypes
{
    public const string Append = "append";
    public const string ReplaceAll = "replace_all";
    public const string InsertAfter = "insert_after";

    /// <summary>Sostituisce il contenuto di un blocco esistente (es. inserire una frase dentro un paragrafo).</summary>
    public const string UpdateBlock = "update_block";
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

    /// <summary>Per insert_after: id del blocco esistente dopo cui inserire i nuovi blocchi.</summary>
    public string? AfterId { get; set; }

    /// <summary>Per update_block: id del blocco esistente il cui contenuto va sostituito.</summary>
    public string? BlockId { get; set; }
}

/// <summary>Stato di un blocco nell'anteprima: invariato, aggiunto o modificato dall'AI.</summary>
public static class AiPreviewChanges
{
    public const string Unchanged = "unchanged";
    public const string Added = "added";
    public const string Modified = "modified";
    public const string Removed = "removed";
}

/// <summary>Blocco dell'anteprima: contenuto completo e stato rispetto alla pagina attuale.</summary>
public sealed class AiPreviewBlock
{
    /// <summary>Id del blocco esistente, null per i blocchi nuovi.</summary>
    public string? Id { get; set; }

    public string Type { get; set; } = BlockTypes.Paragraph;
    public BlockContent Content { get; set; } = new();
    public string Text { get; set; } = string.Empty;

    /// <summary>unchanged, added, modified o removed.</summary>
    public string Change { get; set; } = AiPreviewChanges.Unchanged;

    /// <summary>Contenuto precedente del blocco, presente solo per i blocchi modificati.</summary>
    public BlockContent? OldContent { get; set; }

    /// <summary>Testo precedente del blocco, presente solo per i blocchi modificati.</summary>
    public string? OldText { get; set; }
}

/// <summary>Anteprima delle modifiche proposte dall'AI: la pagina completa come sara alla fine.</summary>
public sealed class AiPreview
{
    /// <summary>Azione che verra eseguita applicando l'anteprima: append, rewrite o generate.</summary>
    public string Action { get; set; } = AiActions.Append;

    /// <summary>Titolo della nuova pagina (solo per generate): la UI lo mostra come titolo della pagina.</summary>
    public string? Title { get; set; }

    /// <summary>Blocchi finali della pagina, con contenuto completo: la UI li rende con gli stessi componenti della pagina.</summary>
    public List<AiPreviewBlock> Blocks { get; set; } = new();
}

/// <summary>Tipi di evento dello streaming strutturato dei blocchi generati dall'AI.</summary>
public static class BlockStreamKinds
{
    public const string Start = "start";
    public const string Reply = "reply";
    public const string PageTitle = "page_title";
    public const string PageTitleEnd = "page_title_end";
    public const string PageCreated = "page_created";
    public const string Inline = "inline";
    public const string OpInfo = "op_info";
    public const string BlockStart = "block_start";
    public const string BlockDelta = "block_delta";
    public const string TableDelta = "table_delta";
    public const string BlockEnd = "block_end";
}

/// <summary>Evento di streaming del contenuto strutturato generato dall'AI (blocchi di pagina).</summary>
public sealed class BlockStreamEvent
{
    public string Kind { get; set; } = string.Empty;
    public string? Delta { get; set; }

    /// <summary>Titolo della pagina creata, solo per l'evento page_created.</summary>
    public string? Title { get; set; }

    /// <summary>Pagina a cui si riferisce lo streaming, quando nota.</summary>
    public string? PageId { get; set; }

    /// <summary>Azione AI in corso (append, rewrite, generate), solo per l'evento start.</summary>
    public string? Action { get; set; }

    public int OpIndex { get; set; }
    public int BlockIndex { get; set; }
    public string? OpType { get; set; }
    public string? AfterId { get; set; }
    public string? BlockId { get; set; }
    public string? BlockType { get; set; }
    public int Row { get; set; }
    public int Col { get; set; }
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

    /// <summary>Decisione completa presa da JEV (azione, nuova pagina, genitore).</summary>
    public AiDecision? Decision { get; set; }

    /// <summary>Titolo proposto dal modello per una nuova pagina.</summary>
    public string? PageTitle { get; set; }
}

/// <summary>Payload di POST /api/pages/{id}/ai.</summary>
public sealed class PageAiRequest
{
    public string Message { get; set; } = string.Empty;
    public string Action { get; set; } = AiActions.Auto;
    public List<ChatEntry> History { get; set; } = new();
    public string Language { get; set; } = "it";
    public string DetailLevel { get; set; } = "base";
}

/// <summary>Risposta di POST /api/pages/{id}/ai/apply: stato aggiornato e pagina eventualmente creata.</summary>
public sealed class ApplyAiResponse
{
    public List<Block> Blocks { get; set; } = new();
    public bool IsEmpty { get; set; }

    /// <summary>Pagina su cui sono stati applicati i blocchi (la nuova pagina se creata).</summary>
    public string PageId { get; set; } = string.Empty;

    /// <summary>True se l'applicazione ha creato una nuova pagina.</summary>
    public bool PageCreated { get; set; }

    public List<PageTreeNode>? Tree { get; set; }
    public List<PageTreeNode>? Favorites { get; set; }
}
