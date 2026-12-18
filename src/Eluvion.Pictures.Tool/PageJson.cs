using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Eluvion.Pictures.Tool;

/// <summary>The given value as JSON for a page, a property that holds nothing left out.</summary>
public sealed class PageJson<T>(T value)
{
    private static readonly JsonSerializerOptions OPTIONS = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    /// <summary>The value as a node of the page's JSON.</summary>
    public JsonNode? Node() => JsonSerializer.SerializeToNode(value, OPTIONS);
}
