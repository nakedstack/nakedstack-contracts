using System.Text.Json.Serialization;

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

    public static readonly IReadOnlySet<string> All = new HashSet<string>
    {
        Paragraph, Heading1, Heading2, Heading3, BulletedListItem, NumberedListItem,
        Toggle, Code, Divider, Quote, Subpage, Callout, Image,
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

/// <summary>Payload di riordino blocchi (PUT /api/blocks/reorder).</summary>
public sealed class ReorderBlocksRequest
{
    [JsonPropertyName("page_id")]
    public string PageId { get; set; } = string.Empty;

    [JsonPropertyName("ordered_ids")]
    public List<string> OrderedIds { get; set; } = new();
}
