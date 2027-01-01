using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Eluvion.Misc;

namespace Eluvion.Pictures.Tool;

/// <summary>Value as a page draws it, without its empty properties.</summary>
public sealed class AsDrawing<T>(T value) : DrawingEnvelope(() =>
    new NoNull<JsonNode>(() =>
        JsonSerializer.SerializeToNode(value, WithoutEmptyProperties())
    ).Value()
)
{
    private static JsonSerializerOptions WithoutEmptyProperties() =>
        new()
        {
            TypeInfoResolver = new DefaultJsonTypeInfoResolver
            {
                Modifiers = { OmitEmptyProperties }
            }
        };

    private static void OmitEmptyProperties(JsonTypeInfo described)
    {
        foreach (var property in
            described.Properties
                .Where(property => !AlwaysWritten(property))
        )
            property.ShouldSerialize = (_, held) =>
                JsonSerializer.Serialize(held, property.PropertyType, described.Options) is not ("\"\"" or "[]" or "{}");
    }

    private static bool AlwaysWritten(JsonPropertyInfo property) =>
        DeclaredIgnores(property)
            .Any(ignoring => ignoring.Condition == JsonIgnoreCondition.Never);

    private static IEnumerable<JsonIgnoreAttribute> DeclaredIgnores(JsonPropertyInfo property) =>
        new NullFallback<ICustomAttributeProvider, IEnumerable<JsonIgnoreAttribute>>(
            () => property.AttributeProvider,
            declared =>
                declared.GetCustomAttributes(typeof(JsonIgnoreAttribute), false)
                    .OfType<JsonIgnoreAttribute>(),
            () => []
        ).Value();
}
