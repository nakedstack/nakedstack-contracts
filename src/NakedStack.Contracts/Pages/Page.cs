using System.Text.Json.Serialization;

namespace NakedStack.Contracts.Pages;

/// <summary>Tipo di nodo dell'albero: pagina di contenuto o cartella contenitore.</summary>
public static class PageKinds
{
    public const string Page = "page";
    public const string Folder = "folder";
}

/// <summary>Profilo di una pagina o cartella: sintesi, tag, temi, argomenti, toni, riflessioni e altri tratti utili a JEV.</summary>
public sealed class ContentProfile
{
    public string Summary { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public List<string> Themes { get; set; } = new();
    public List<string> Topics { get; set; } = new();
    public List<string> Keywords { get; set; } = new();
    public List<string> Synonyms { get; set; } = new();
    public List<string> Entities { get; set; } = new();
    public List<string> ContentTypes { get; set; } = new();
    public List<string> Tones { get; set; } = new();
    public List<string> Reflections { get; set; } = new();
    public List<string> Questions { get; set; } = new();
    public List<string> OpenQuestions { get; set; } = new();
    public List<string> Prerequisites { get; set; } = new();
    public List<string> RelatedTopics { get; set; } = new();
    public List<string> UseCases { get; set; } = new();
    public List<string> Examples { get; set; } = new();
    public List<string> Risks { get; set; } = new();
    public List<string> NextSteps { get; set; } = new();
    public List<string> Sources { get; set; } = new();
    public List<string> PlacementHints { get; set; } = new();
    public List<string> NotBelongsHere { get; set; } = new();
    public string Audience { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Maturity { get; set; } = string.Empty;

    // Caratteristiche estese
    public List<string> KeyConcepts { get; set; } = new();
    public List<string> Glossary { get; set; } = new();
    public List<string> CommonMisconceptions { get; set; } = new();
    public List<string> BestPractices { get; set; } = new();
    public List<string> AntiPatterns { get; set; } = new();
    public List<string> Comparisons { get; set; } = new();
    public List<string> History { get; set; } = new();
    public List<string> Standards { get; set; } = new();
    public List<string> Tools { get; set; } = new();
    public List<string> Technologies { get; set; } = new();
    public List<string> Languages { get; set; } = new();
    public List<string> Frameworks { get; set; } = new();
    public List<string> Libraries { get; set; } = new();
    public List<string> Commands { get; set; } = new();
    public List<string> Formulas { get; set; } = new();
    public List<string> CodeSnippets { get; set; } = new();
    public List<string> DataStructures { get; set; } = new();
    public List<string> Algorithms { get; set; } = new();
    public List<string> Patterns { get; set; } = new();
    public List<string> Architectures { get; set; } = new();
    public List<string> Security { get; set; } = new();
    public List<string> Performance { get; set; } = new();
    public List<string> Testing { get; set; } = new();
    public List<string> Deployment { get; set; } = new();
    public List<string> Troubleshooting { get; set; } = new();
    public List<string> Faq { get; set; } = new();
    public List<string> Checklists { get; set; } = new();
    public List<string> DecisionCriteria { get; set; } = new();
    public List<string> Tradeoffs { get; set; } = new();
    public List<string> Limitations { get; set; } = new();
    public List<string> Alternatives { get; set; } = new();
    public List<string> Dependencies { get; set; } = new();
    public List<string> Compatibility { get; set; } = new();
    public List<string> Versions { get; set; } = new();
    public List<string> Licenses { get; set; } = new();
    public List<string> Costs { get; set; } = new();
    public List<string> Complexity { get; set; } = new();
    public List<string> LearningPath { get; set; } = new();
    public List<string> Exercises { get; set; } = new();
    public List<string> Projects { get; set; } = new();
    public List<string> References { get; set; } = new();
    public List<string> Aliases { get; set; } = new();
    public List<string> Abbreviations { get; set; } = new();
    public List<string> Acronyms { get; set; } = new();
    public List<string> Metrics { get; set; } = new();
    public List<string> Benchmarks { get; set; } = new();
    public List<string> CounterExamples { get; set; } = new();
    public List<string> Analogies { get; set; } = new();
    public List<string> Quotes { get; set; } = new();
    public List<string> OpenProblems { get; set; } = new();
    public List<string> ResearchDirections { get; set; } = new();
    public List<string> Ethics { get; set; } = new();
    public List<string> Regulations { get; set; } = new();
    public List<string> Accessibility { get; set; } = new();
    public List<string> Scalability { get; set; } = new();
    public List<string> Reliability { get; set; } = new();
    public List<string> Observability { get; set; } = new();
    public List<string> Maintainability { get; set; } = new();
    public List<string> Usability { get; set; } = new();
    public List<string> Interoperability { get; set; } = new();
    public List<string> Portability { get; set; } = new();
    public List<string> Extensibility { get; set; } = new();
    public List<string> Modularity { get; set; } = new();
    public List<string> Reusability { get; set; } = new();
    public List<string> Testability { get; set; } = new();
    public List<string> Documentation { get; set; } = new();
    public List<string> Community { get; set; } = new();
    public List<string> Ecosystem { get; set; } = new();
    public List<string> Stability { get; set; } = new();
    public List<string> Popularity { get; set; } = new();
    public List<string> Adoption { get; set; } = new();
    public List<string> LearningCurve { get; set; } = new();

    /// <summary>Impronta del contenuto usata per capire se il profilo e aggiornato.</summary>
    public string Signature { get; set; } = string.Empty;
}

/// <summary>Pagina dell'editor a blocchi.</summary>
public class Page
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = "Nuova pagina";

    /// <summary>page oppure folder.</summary>
    public string Kind { get; set; } = PageKinds.Page;

    /// <summary>Profilo della pagina o cartella.</summary>
    public ContentProfile? Profile { get; set; }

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
