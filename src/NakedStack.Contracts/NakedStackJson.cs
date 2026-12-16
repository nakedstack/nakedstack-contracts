using System.Text.Json;
using System.Text.Json.Serialization;

namespace NakedStack.Contracts;

/// <summary>
/// Opzioni di serializzazione condivise tra API e client.
/// Il formato JSON e camelCase, compatibile con il frontend Next.js.
/// </summary>
public static class NakedStackJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DictionaryKeyPolicy = null,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = true,
    };
}
