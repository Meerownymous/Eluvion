using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Eluvion.Misc;

namespace Eluvion.Pictures.Tool;

/// <summary>The given value as a page draws it, a property that holds nothing left out.</summary>
public sealed class AsDrawing<T>(T value) : IDrawing
{
    private readonly JsonSerializerOptions options = new()
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers = { LeftOutEmpty }
        }
    };

    public JsonNode Json() =>
        new NoNull<JsonNode>(() =>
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
        Ignorings(property.AttributeProvider)
            .Any(ignoring => ignoring.Condition == JsonIgnoreCondition.Never);

    // the JsonIgnore attributes a property is declared with
    private static IEnumerable<JsonIgnoreAttribute> Ignorings(ICustomAttributeProvider? attributes) =>
        // System.Text.Json answers null for a property that no member of the class declares.
        new NullFallback<ICustomAttributeProvider, IEnumerable<JsonIgnoreAttribute>>(
            () => attributes,
            declared =>
                declared.GetCustomAttributes(typeof(JsonIgnoreAttribute), false)
                    .OfType<JsonIgnoreAttribute>(),
            () => []
        ).Value();
}
