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
            Modifiers = { LeaveOutEmptyProperties }
        }
    };

    public JsonNode Json() =>
        new NoNull<JsonNode>(() =>
            JsonSerializer.SerializeToNode(value, options)
        ).Value();

    private static void LeaveOutEmptyProperties(JsonTypeInfo described)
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
        // System.Text.Json answers null for a property that no member of the class declares.
        new NullFallback<ICustomAttributeProvider, IEnumerable<JsonIgnoreAttribute>>(
            () => property.AttributeProvider,
            declared =>
                declared.GetCustomAttributes(typeof(JsonIgnoreAttribute), false)
                    .OfType<JsonIgnoreAttribute>(),
            () => []
        ).Value();
}
