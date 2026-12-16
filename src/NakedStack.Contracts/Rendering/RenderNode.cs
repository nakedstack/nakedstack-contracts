namespace NakedStack.Contracts.Rendering;

/// <summary>
/// Nodo di rendering gia interpretato dal server: il client si limita a mapparlo su un elemento HTML.
/// Tipi: paragraph, code, table, table-head, table-body, table-row, table-cell, ul, ol, li,
/// text, inline-code, bold, keyword.
/// </summary>
public sealed class RenderNode
{
    public string Type { get; set; } = "paragraph";
    public string? Text { get; set; }
    public string? Language { get; set; }
    public List<RenderNode>? Children { get; set; }
}
