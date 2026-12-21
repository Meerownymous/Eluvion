using System.Text.Json.Serialization;

namespace Eluvion.Pictures.Tool;

/// <summary>A picture of a run as a test writes it: its title, the passages of its steps, its use case, and its outcome.</summary>
public sealed record Picture(
    string Title,
    IReadOnlyList<PicturedPassage> Passages,
    string UseCase = "",
    string Result = "",
    string Escaped = ""
);

/// <summary>A passage of a pictured run: the step by its name and its full name, what it did, and the value it did it with.</summary>
public sealed record PicturedPassage(
    string Step,
    string Deed,
    string Value = "",
    [property: JsonPropertyName("type")] string FullName = ""
);
