using System.Text.Json.Serialization;

namespace Eluvion.Pictures.Tests;

/// <summary>Post with its tags, which JSON leaves out if they are the default.</summary>
public sealed record TaggedPost(
    string Title,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] IReadOnlyList<string> Tags
);
