using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Eluvion.Misc;

namespace Eluvion.Pictures.Tool;

/// <summary>The given value as JSON for a page, a property that holds nothing left out.</summary>
public sealed class PageJson<T>(T value)
{
    private readonly JsonSerializerOptions options = new()
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers = { LeftOutEmpty }
        }
    };

    /// <summary>The value as a node of the page's JSON.</summary>
    public JsonNode Node() =>
        new ArrivedScalar<JsonNode>(() =>
            JsonSerializer.SerializeToNode(value, options)
        ).Value();

    // a property whose JSON is an empty text, list or object is left out, save one that is never to be ignored
    private static void LeftOutEmpty(JsonTypeInfo described)
    {
        foreach (var property in
            described.Properties
                .Where(property => !AlwaysWritten(property))
        )
            property.ShouldSerialize = (_, held) =>
                JsonSerializer.Serialize(held, property.PropertyType, described.Options) is not ("\"\"" or "[]" or "{}");
    }

    private static bool AlwaysWritten(JsonPropertyInfo property) =>
        property.AttributeProvider is { } attributes
        && attributes.GetCustomAttributes(typeof(JsonIgnoreAttribute), false)
            .Length > 0;
}
