using System.Text.Json.Serialization;
using NakedStack.Contracts.Chat;
using NakedStack.Contracts.Rag;
using NakedStack.Contracts.Rendering;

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

/// <summary>Voce dell'elenco delle mappe concettuali disponibili.</summary>
public sealed class ConceptMapSummary
{
    public string TopicId { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public long ConceptMapId { get; set; }
    public int Version { get; set; }

    /// <summary>Pagina o cartella che contiene il grafico; null se il grafico e in radice.</summary>
    public string? ParentPageId { get; set; }

    [JsonPropertyName("is_favorite")]
    public bool IsFavorite { get; set; }

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; } = string.Empty;

    [JsonPropertyName("deleted_at")]
    public string? DeletedAt { get; set; }
}

/// <summary>Payload di PUT /api/concept-map/{id}/topic.</summary>
public sealed class UpdateConceptMapTopicRequest
{
    public string Topic { get; set; } = string.Empty;
}

/// <summary>Risposta di POST /api/concept-map/{id}/favorite.</summary>
public sealed class ConceptMapFavoriteResponse
{
    [JsonPropertyName("is_favorite")]
    public bool IsFavorite { get; set; }
}

/// <summary>Risposta di GET /api/concept-map/list.</summary>
public sealed class ConceptMapListResponse
{
    public List<ConceptMapSummary> Items { get; set; } = new();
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

/// <summary>Nodo collegato a un nodo della mappa, con direzione della relazione.</summary>
public sealed class NodeConnection
{
    public string OtherNodeId { get; set; } = string.Empty;
    public string OtherNodeLabel { get; set; } = string.Empty;
    public string Relation { get; set; } = string.Empty;

    /// <summary>"incoming" o "outgoing".</summary>
    public string Direction { get; set; } = "outgoing";
}

/// <summary>Dati di un nodo gia pronti per il componente di rendering.</summary>
public sealed class FlowNodeData
{
    public string Label { get; set; } = string.Empty;
    public string Group { get; set; } = "concetto";
    public string Description { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string TextColor { get; set; } = "#FFFFFF";
    public string BorderColor { get; set; } = "#FFFFFF";

    /// <summary>Nodi collegati (entranti e uscenti) per il pannello di dettaglio.</summary>
    public List<NodeConnection> Connections { get; set; } = new();
}

/// <summary>Nodo della mappa pronto per il rendering: posizione, tipo e dati calcolati dal server.</summary>
public sealed class FlowNode
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = "conceptNode";
    public NodePosition Position { get; set; } = new();
    public FlowNodeData Data { get; set; } = new();
}

/// <summary>Dati di un arco gia pronti per il rendering.</summary>
public sealed class FlowEdgeData
{
    public string Relation { get; set; } = string.Empty;
    public string EdgeColor { get; set; } = "#E2E6ED";

    /// <summary>Id dei nodi per cui questo arco va evidenziato (antenati inclusi).</summary>
    public List<string> HighlightForNodeIds { get; set; } = new();
}

/// <summary>Arco della mappa pronto per il rendering.</summary>
public sealed class FlowEdge
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = "conceptEdge";
    public string Source { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public FlowEdgeData Data { get; set; } = new();
}

/// <summary>Voce della legenda colori.</summary>
public sealed class LegendEntry
{
    public string Group { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}

/// <summary>Mappa pronta al rendering: nodi posizionati, archi, legenda e metadati di versione.</summary>
public sealed class ConceptMapView
{
    public string Topic { get; set; } = string.Empty;
    public List<FlowNode> Nodes { get; set; } = new();
    public List<FlowEdge> Edges { get; set; } = new();
    public List<LegendEntry> Legend { get; set; } = new();
    public long? ConceptMapId { get; set; }
    public int Version { get; set; } = 1;
    public List<ConceptMapVersion> Versions { get; set; } = new();
    public bool Cached { get; set; }
    public string Layout { get; set; } = "radial";
}

/// <summary>Payload di POST /api/node-description: il server ricava nodo, argomento e collegamenti dalla mappa salvata.</summary>
public sealed class NodeDescriptionRequest
{
    public long ConceptMapId { get; set; }
    public string NodeId { get; set; } = string.Empty;
    public string Language { get; set; } = "it";
    public string DetailLevel { get; set; } = "base";
    public bool Regenerate { get; set; }
}

/// <summary>Risposta di POST /api/node-description.</summary>
public sealed class NodeDescriptionResponse
{
    public string Description { get; set; } = string.Empty;

    /// <summary>Descrizione gia interpretata in nodi di rendering.</summary>
    public List<RenderNode> DescriptionBlocks { get; set; } = new();

    public bool Cached { get; set; }
}

/// <summary>Risposta di POST /api/node-chat: risposta AI gia interpretata per il rendering.</summary>
public sealed class NodeChatResponse
{
    public string Reply { get; set; } = string.Empty;
    public List<RenderNode> ReplyBlocks { get; set; } = new();

    /// <summary>Passaggi di conoscenza recuperati dalla memoria vettoriale e usati come contesto.</summary>
    public List<RagChunk> Sources { get; set; } = new();
}

/// <summary>Payload di POST /api/node-chat: il server ricava il contesto del nodo dalla mappa salvata.</summary>
public sealed class NodeChatRequest
{
    public long ConceptMapId { get; set; }
    public string NodeId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public List<ChatEntry> History { get; set; } = new();
    public string Language { get; set; } = "it";
    public string DetailLevel { get; set; } = "base";
}

/// <summary>Posizione di un nodo inviata dal client dopo il drag.</summary>
public sealed class NodePositionEntry
{
    public string Id { get; set; } = string.Empty;
    public double X { get; set; }
    public double Y { get; set; }
}

/// <summary>Payload di PUT /api/concept-map/positions: posizioni finali dopo il drag.</summary>
public sealed class SavePositionsRequest
{
    public long ConceptMapId { get; set; }
    public List<NodePositionEntry> Nodes { get; set; } = new();
}
