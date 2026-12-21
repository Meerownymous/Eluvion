using System.Text.Json.Serialization;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// A picture of a run as a test writes it: its title, what the steps of the run did, the use case that ran, and what
/// came out or what escaped. A picture of a stretch of code names no use case and neither of the two.
/// </summary>
public sealed record Picture(
    string Title,
    IReadOnlyList<PicturedPassage> Passages,
    string UseCase = "",
    string? Result = null,
    string? Escaped = null
);

/// <summary>A passage of a pictured run: the step by its name and its full name, what it did, and the value it did it with.</summary>
public sealed record PicturedPassage(
    string Step,
    string Deed,
    string Value = "",
    [property: JsonPropertyName("type")] string FullName = ""
);
