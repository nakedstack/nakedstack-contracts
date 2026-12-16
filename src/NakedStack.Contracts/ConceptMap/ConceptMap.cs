using System.Text.Json.Serialization;

namespace NakedStack.Contracts.ConceptMap;

/// <summary>Nodo grezzo della mappa concettuale.</summary>
public sealed class RawGraphNode
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Group { get; set; } = "concetto";
}

/// <summary>Arco grezzo della mappa concettuale.</summary>
public sealed class RawGraphEdge
{
    public string Source { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public string Relation { get; set; } = string.Empty;
}

/// <summary>Posizione salvata di un nodo.</summary>
public sealed class NodePosition
{
    public double X { get; set; }
    public double Y { get; set; }
}

/// <summary>Payload persistito della mappa concettuale.</summary>
public sealed class ConceptMapPayload
{
    public string Topic { get; set; } = string.Empty;
    public List<RawGraphNode> Nodes { get; set; } = new();
    public List<RawGraphEdge> Edges { get; set; } = new();
    public Dictionary<string, NodePosition>? Positions { get; set; }
}

/// <summary>Voce dell'elenco versioni di una mappa.</summary>
public sealed class ConceptMapVersion
{
    public long Id { get; set; }
    public int Version { get; set; }

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; } = string.Empty;
}

/// <summary>Risposta di GET /api/concept-map?topicId=... (solo elenco versioni).</summary>
public sealed class ConceptMapVersionsResponse
{
    public List<ConceptMapVersion> Versions { get; set; } = new();
}

/// <summary>Risposta completa di GET/POST /api/concept-map.</summary>
public sealed class ConceptMapResponse
{
    public string Topic { get; set; } = string.Empty;
    public List<RawGraphNode> Nodes { get; set; } = new();
    public List<RawGraphEdge> Edges { get; set; } = new();
    public Dictionary<string, NodePosition>? Positions { get; set; }
    public long? ConceptMapId { get; set; }
    public int Version { get; set; } = 1;
    public List<ConceptMapVersion> Versions { get; set; } = new();
    public bool Cached { get; set; }
}

/// <summary>Payload di POST /api/concept-map.</summary>
public sealed class GenerateConceptMapRequest
{
    public string Topic { get; set; } = string.Empty;
    public string? TopicId { get; set; }
    public string Language { get; set; } = "it";
    public bool Regenerate { get; set; }

    /// <summary>Layout richiesto: "radial" (default) o "dagre".</summary>
    public string? Layout { get; set; }
}

/// <summary>Payload di PUT /api/concept-map (salvataggio posizioni).</summary>
public sealed class UpdateConceptMapPositionsRequest
{
    public long ConceptMapId { get; set; }
    public Dictionary<string, NodePosition> Positions { get; set; } = new();
}

/// <summary>Risposta generica di conferma.</summary>
public sealed class SuccessResponse
{
    public bool Success { get; set; } = true;
}

/// <summary>Nodo della mappa con posizione calcolata dal layout server-side.</summary>
public sealed class PositionedNode
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Group { get; set; } = "concetto";
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public string Color { get; set; } = string.Empty;
}

/// <summary>Arco della mappa con estremi e stile calcolati dal server.</summary>
public sealed class PositionedEdge
{
    public string Id { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public string Relation { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}

/// <summary>Mappa pronta al rendering: nodi posizionati, archi e metadati di versione.</summary>
public sealed class ConceptMapView
{
    public string Topic { get; set; } = string.Empty;
    public List<PositionedNode> Nodes { get; set; } = new();
    public List<PositionedEdge> Edges { get; set; } = new();
    public long? ConceptMapId { get; set; }
    public int Version { get; set; } = 1;
    public List<ConceptMapVersion> Versions { get; set; } = new();
    public bool Cached { get; set; }
    public string Layout { get; set; } = "radial";
}

/// <summary>Payload di PUT /api/concept-map/positions: posizioni finali dopo il drag.</summary>
public sealed class SavePositionsRequest
{
    public long ConceptMapId { get; set; }
    public Dictionary<string, NodePosition> Positions { get; set; } = new();
}
