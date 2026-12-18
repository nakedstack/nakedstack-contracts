using NakedStack.Contracts.Rendering;

namespace NakedStack.Contracts.Rag;

/// <summary>Passaggio di conoscenza recuperato dalla memoria vettoriale.</summary>
public sealed class RagChunk
{
    public long Id { get; set; }
    public string SourceType { get; set; } = string.Empty;
    public string SourceId { get; set; } = string.Empty;
    public string? PageId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    /// <summary>Similarita coseno calcolata dal database vettoriale (0..1).</summary>
    public double Score { get; set; }

    /// <summary>Pertinenza stimata da JEV (0..1), presente quando il rerank e attivo.</summary>
    public double? RerankScore { get; set; }
}

/// <summary>Payload di POST /api/rag/search.</summary>
public sealed class RagSearchRequest
{
    public string Query { get; set; } = string.Empty;
    public int TopK { get; set; } = 5;
    public bool Rerank { get; set; } = true;
}

/// <summary>Risposta di POST /api/rag/search.</summary>
public sealed class RagSearchResponse
{
    public string Query { get; set; } = string.Empty;
    public List<RagChunk> Chunks { get; set; } = new();
}

/// <summary>Voce della memoria vettoriale mostrata nella pagina di gestione.</summary>
public sealed class RagMemoryItem
{
    public long Id { get; set; }
    public string SourceType { get; set; } = string.Empty;
    public string SourceId { get; set; } = string.Empty;
    public string? PageId { get; set; }
    public string? PageTitle { get; set; }
    public bool PageDeleted { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    /// <summary>Contenuto interpretato in nodi di rendering per la visualizzazione formattata.</summary>
    public List<RenderNode> ContentBlocks { get; set; } = new();

    public string CreatedAt { get; set; } = string.Empty;
    public string UpdatedAt { get; set; } = string.Empty;
}

/// <summary>Risposta di GET /api/rag/memory.</summary>
public sealed class RagMemoryListResponse
{
    public List<RagMemoryItem> Items { get; set; } = new();
    public long Total { get; set; }
}

/// <summary>Risposta di POST /api/rag/memory/cleanup.</summary>
public sealed class RagCleanupResponse
{
    public int Deleted { get; set; }
}

/// <summary>Statistiche della memoria vettoriale.</summary>
public sealed class RagStatsResponse
{
    public long Chunks { get; set; }
    public long Pages { get; set; }
    public string EmbeddingModel { get; set; } = string.Empty;
    public string DecisionModel { get; set; } = string.Empty;
}

/// <summary>Risposta di POST /api/rag/reindex.</summary>
public sealed class ReindexResponse
{
    public int Pages { get; set; }
    public int Chunks { get; set; }
}
