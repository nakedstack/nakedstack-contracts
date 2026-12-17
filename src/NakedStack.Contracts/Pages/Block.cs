using System.Text.Json.Serialization;
using NakedStack.Contracts.Ai;

namespace NakedStack.Contracts.Pages;

/// <summary>Tipi di blocco supportati dall'editor.</summary>
public static class BlockTypes
{
    public const string Paragraph = "paragraph";
    public const string Heading1 = "heading_1";
    public const string Heading2 = "heading_2";
    public const string Heading3 = "heading_3";
    public const string BulletedListItem = "bulleted_list_item";
    public const string NumberedListItem = "numbered_list_item";
    public const string Toggle = "toggle";
    public const string Code = "code";
    public const string Divider = "divider";
    public const string Quote = "quote";
    public const string Subpage = "subpage";
    public const string Callout = "callout";
    public const string Image = "image";
    public const string Table = "table";

    public static readonly IReadOnlySet<string> All = new HashSet<string>
    {
        Paragraph, Heading1, Heading2, Heading3, BulletedListItem, NumberedListItem,
        Toggle, Code, Divider, Quote, Subpage, Callout, Image, Table,
    };
}

/// <summary>Formattazione inline di uno span di testo.</summary>
public sealed class RichTextAnnotations
{
    public bool Bold { get; set; }
    public bool Italic { get; set; }
    public bool Underline { get; set; }
    public bool Strikethrough { get; set; }
    public bool Code { get; set; }
    public string? Link { get; set; }
}

/// <summary>Porzione di testo con annotazioni.</summary>
public sealed class RichTextSpan
{
    public string Text { get; set; } = string.Empty;
    public RichTextAnnotations Annotations { get; set; } = new();
}

/// <summary>Contenuto tipizzato di un blocco.</summary>
public sealed class BlockContent
{
    [JsonPropertyName("rich_text")]
    public List<RichTextSpan>? RichText { get; set; }

    public string? Language { get; set; }
    public string? Url { get; set; }
    public string? Caption { get; set; }
    public string? Icon { get; set; }

    [JsonPropertyName("page_id")]
    public string? PageId { get; set; }

    public bool? Expanded { get; set; }

    /// <summary>Righe della tabella (la prima riga e l'intestazione) per i blocchi di tipo table.</summary>
    public List<List<string>>? Table { get; set; }
}

/// <summary>Blocco di una pagina.</summary>
public sealed class Block
{
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("page_id")]
    public string PageId { get; set; } = string.Empty;

    [JsonPropertyName("parent_block_id")]
    public string? ParentBlockId { get; set; }

    public string Type { get; set; } = BlockTypes.Paragraph;
    public BlockContent Content { get; set; } = new();

    /// <summary>Testo semplice del blocco, derivato da content.rich_text lato server.</summary>
    public string Text { get; set; } = string.Empty;

    public int Position { get; set; }
    public long CreatedAt { get; set; }
    public long UpdatedAt { get; set; }
}

/// <summary>Payload di creazione blocco (POST /api/blocks).</summary>
public sealed class CreateBlockRequest
{
    [JsonPropertyName("page_id")]
    public string PageId { get; set; } = string.Empty;

    [JsonPropertyName("parent_block_id")]
    public string? ParentBlockId { get; set; }

    public string Type { get; set; } = BlockTypes.Paragraph;
    public BlockContent? Content { get; set; }

    /// <summary>Testo semplice: il server lo converte in content.rich_text.</summary>
    public string? Text { get; set; }

    /// <summary>Se valorizzato, il blocco viene inserito subito dopo questo id; altrimenti in fondo.</summary>
    public string? AfterId { get; set; }

    public int? Position { get; set; }
}

/// <summary>Payload di aggiornamento blocco (PUT /api/blocks/{id}).</summary>
public sealed class UpdateBlockRequest
{
    public BlockContent? Content { get; set; }
    public string? Type { get; set; }

    /// <summary>Testo semplice: il server lo converte in content.rich_text.</summary>
    public string? Text { get; set; }

    /// <summary>Stato espanso per i blocchi toggle.</summary>
    public bool? Expanded { get; set; }
}

/// <summary>Payload di riordino blocchi (PUT /api/blocks/reorder): sposta active_id nella posizione di over_id.</summary>
public sealed class ReorderBlocksRequest
{
    [JsonPropertyName("page_id")]
    public string PageId { get; set; } = string.Empty;

    [JsonPropertyName("active_id")]
    public string ActiveId { get; set; } = string.Empty;

    [JsonPropertyName("over_id")]
    public string OverId { get; set; } = string.Empty;
}

/// <summary>Elenco completo dei blocchi di una pagina, restituito dalle operazioni di modifica.</summary>
public sealed class BlocksResponse
{
    public List<Block> Blocks { get; set; } = new();
    public bool IsEmpty { get; set; }
}

/// <summary>Inserimento in blocco di bozze (es. output AI) dopo un blocco o in fondo.</summary>
public sealed class BulkBlocksRequest
{
    public List<BlockDraft> Blocks { get; set; } = new();

    [JsonPropertyName("after_id")]
    public string? AfterId { get; set; }
}

/// <summary>Sostituzione completa dei blocchi di una pagina.</summary>
public sealed class ReplaceBlocksRequest
{
    public List<BlockDraft> Blocks { get; set; } = new();
}

/// <summary>Applicazione delle operazioni proposte dall'AI.</summary>
public sealed class ApplyAiOpsRequest
{
    [JsonPropertyName("block_ops")]
    public List<AiBlockOp> BlockOps { get; set; } = new();

    /// <summary>Decisione di JEV: se prevede una nuova pagina, l'apply la crea e vi inserisce i blocchi.</summary>
    public AiDecision? Decision { get; set; }
}

/// <summary>Richiesta di rielaborazione inline del testo selezionato.</summary>
public sealed class InlineAiRequest
{
    [JsonPropertyName("block_id")]
    public string BlockId { get; set; } = string.Empty;

    [JsonPropertyName("selected_text")]
    public string SelectedText { get; set; } = string.Empty;

    public string Action { get; set; } = "improve";

    [JsonPropertyName("custom_prompt")]
    public string? CustomPrompt { get; set; }
}

/// <summary>Risposta della rielaborazione inline.</summary>
public sealed class InlineAiResponse
{
    public string Text { get; set; } = string.Empty;
}

/// <summary>Risposta all'eliminazione di una pagina: id della pagina su cui navigare e albero aggiornato.</summary>
public sealed class DeletePageResponse
{
    [JsonPropertyName("next_page_id")]
    public string NextPageId { get; set; } = string.Empty;

    public List<PageTreeNode> Tree { get; set; } = new();
    public List<PageTreeNode> Favorites { get; set; } = new();
}

/// <summary>Risposta alla creazione di una pagina: pagina creata e primo blocco paragrafo.</summary>
public sealed class CreatePageResponse
{
    public Page Page { get; set; } = new();
    public Block Block { get; set; } = new();
}

/// <summary>Risposta alla creazione di un blocco: blocco creato e stato aggiornato della pagina.</summary>
public sealed class CreateBlockResponse
{
    public Block Block { get; set; } = new();
    public List<Block> Blocks { get; set; } = new();
    public bool IsEmpty { get; set; }
}

/// <summary>Risposta all'eliminazione di un blocco: stato aggiornato della pagina.</summary>
public sealed class DeleteBlockResponse
{
    public List<Block> Blocks { get; set; } = new();
    public bool IsEmpty { get; set; }
}

/// <summary>Risposta all'eliminazione definitiva di una pagina: albero aggiornato.</summary>
public sealed class PermanentDeleteResponse
{
    public List<PageTreeNode> Tree { get; set; } = new();
    public List<PageTreeNode> Favorites { get; set; } = new();
}

/// <summary>Risposta all'aggiornamento di un blocco: blocco aggiornato e stato della pagina.</summary>
public sealed class UpdateBlockResponse
{
    public Block Block { get; set; } = new();
    public List<Block> Blocks { get; set; } = new();
    public bool IsEmpty { get; set; }
}
