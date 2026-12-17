using System.Text.Json.Serialization;

namespace NakedStack.Contracts.Pages;

/// <summary>Tipo di nodo dell'albero: pagina di contenuto o cartella contenitore.</summary>
public static class PageKinds
{
    public const string Page = "page";
    public const string Folder = "folder";
}

/// <summary>Pagina dell'editor a blocchi.</summary>
public class Page
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = "Nuova pagina";

    /// <summary>page oppure folder.</summary>
    public string Kind { get; set; } = PageKinds.Page;

    [JsonPropertyName("parent_id")]
    public string? ParentId { get; set; }

    public string? Icon { get; set; }
    public string? Cover { get; set; }

    [JsonPropertyName("is_favorite")]
    public bool IsFavorite { get; set; }

    public long CreatedAt { get; set; }
    public long UpdatedAt { get; set; }
    public long? DeletedAt { get; set; }

    /// <summary>Data di eliminazione gia formattata per la UI (es. "16 dicembre 2026").</summary>
    public string? DeletedAtLabel { get; set; }
}

/// <summary>Risposta di GET /api/pages: albero completo, preferiti gia separati e prima pagina per il redirect.</summary>
public sealed class PageTreeResponse
{
    public List<PageTreeNode> Tree { get; set; } = new();
    public List<PageTreeNode> Favorites { get; set; } = new();

    /// <summary>Id della prima pagina radice, vuoto se non esistono pagine.</summary>
    public string FirstPageId { get; set; } = string.Empty;
}

/// <summary>Nodo dell'albero delle pagine restituito da GET /api/pages.</summary>
public sealed class PageTreeNode : Page
{
    public List<PageTreeNode> Children { get; set; } = new();
}

/// <summary>Risposta di GET /api/pages/{id}.</summary>
public sealed class PageWithBlocks
{
    public Page Page { get; set; } = new();
    public List<Block> Blocks { get; set; } = new();

    /// <summary>True quando la pagina contiene solo un paragrafo vuoto (mostra i suggerimenti).</summary>
    public bool IsEmpty { get; set; }
}

/// <summary>Payload di creazione pagina (POST /api/pages).</summary>
public sealed class CreatePageRequest
{
    public string? Title { get; set; }

    [JsonPropertyName("parent_id")]
    public string? ParentId { get; set; }

    public string? Icon { get; set; }

    /// <summary>page (default) oppure folder.</summary>
    public string? Kind { get; set; }
}

/// <summary>Payload di aggiornamento parziale pagina (PUT /api/pages/{id}).</summary>
public sealed class UpdatePageRequest
{
    public string? Title { get; set; }

    [JsonPropertyName("parent_id")]
    public Optional<string?> ParentId { get; set; }

    public Optional<string?> Icon { get; set; }
    public Optional<string?> Cover { get; set; }

    [JsonPropertyName("is_favorite")]
    public Optional<bool> IsFavorite { get; set; }
}

/// <summary>Risposta di PUT /api/pages/{id}: pagina aggiornata e albero completo.</summary>
public sealed class UpdatePageResponse
{
    public Page Page { get; set; } = new();
    public List<PageTreeNode> Tree { get; set; } = new();
    public List<PageTreeNode> Favorites { get; set; } = new();
}

/// <summary>Risposta di POST /api/pages/{id}/favorite: pagina aggiornata e albero completo.</summary>
public sealed class ToggleFavoriteResponse
{
    public Page Page { get; set; } = new();
    public List<PageTreeNode> Tree { get; set; } = new();
    public List<PageTreeNode> Favorites { get; set; } = new();
}

/// <summary>Risposta di POST /api/pages/{id}/restore: pagina ripristinata e albero completo.</summary>
public sealed class RestorePageResponse
{
    public Page Page { get; set; } = new();
    public List<PageTreeNode> Tree { get; set; } = new();
    public List<PageTreeNode> Favorites { get; set; } = new();
}
