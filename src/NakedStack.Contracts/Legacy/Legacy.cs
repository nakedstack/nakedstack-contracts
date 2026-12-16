namespace NakedStack.Contracts.Legacy;

/// <summary>Lingue supportate dal motore AI.</summary>
public static class Languages
{
    public const string Italian = "it";
    public const string English = "en";
    public const string Spanish = "es";
    public const string French = "fr";

    public static readonly IReadOnlySet<string> All = new HashSet<string> { Italian, English, Spanish, French };
}

/// <summary>Livelli di dettaglio della spiegazione.</summary>
public static class DetailLevels
{
    public const string Base = "base";
    public const string Intermediate = "intermedio";
    public const string Advanced = "avanzato";

    public static readonly IReadOnlySet<string> All = new HashSet<string> { Base, Intermediate, Advanced };
}

/// <summary>Risposta strutturata di POST /api/search.</summary>
public sealed class ParsedResponse
{
    public string Text { get; set; } = string.Empty;
    public List<string> Keywords { get; set; } = new();
    public List<string> RelatedTopics { get; set; } = new();
}

/// <summary>Payload di POST /api/search.</summary>
public sealed class SearchRequest
{
    public string Query { get; set; } = string.Empty;
    public string Language { get; set; } = Languages.Italian;
    public string DetailLevel { get; set; } = DetailLevels.Base;
}

/// <summary>Payload di POST /api/expand.</summary>
public sealed class ExpandRequest
{
    public string Paragraph { get; set; } = string.Empty;
    public string Term { get; set; } = string.Empty;
    public string Language { get; set; } = Languages.Italian;
    public string DetailLevel { get; set; } = DetailLevels.Base;
    public string? CustomInstruction { get; set; }
}

/// <summary>Risposta di POST /api/expand.</summary>
public sealed class ExpandResponse
{
    public string Term { get; set; } = string.Empty;
    public string Original { get; set; } = string.Empty;
    public string Expanded { get; set; } = string.Empty;
}

/// <summary>Payload di POST /api/suggestions.</summary>
public sealed class SuggestionsRequest
{
    public string Topic { get; set; } = string.Empty;
    public string? Context { get; set; }
    public string Language { get; set; } = Languages.Italian;
}

/// <summary>Risposta di POST /api/suggestions.</summary>
public sealed class SuggestionsResponse
{
    public string Topic { get; set; } = string.Empty;
    public List<string> Suggestions { get; set; } = new();
}

/// <summary>Payload di POST /api/title.</summary>
public sealed class TitleRequest
{
    public string Query { get; set; } = string.Empty;
    public string? Context { get; set; }
}

/// <summary>Risposta di POST /api/title.</summary>
public sealed class TitleResponse
{
    public string Title { get; set; } = string.Empty;
}

/// <summary>Risposta di errore uniforme delle API.</summary>
public sealed class ErrorResponse
{
    public string Error { get; set; } = string.Empty;
}
