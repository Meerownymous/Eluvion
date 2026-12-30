using System.Text.Json.Serialization;

namespace Eluvion.Pictures.Tool;

/// <summary>Picture of a run as a test writes it, with its title, the passages of its steps, its use case and its outcome.</summary>
public sealed record Picture(
    string Title,
    IReadOnlyList<PicturedPassage> Passages,
    string UseCase = "",
    string Result = "",
    string Escaped = ""
);

/// <summary>Passage of a pictured run, with the step's name and full name, what the step did and the value it used.</summary>
public sealed record PicturedPassage(
    string Step,
    string Deed,
    string Value = "",
    [property: JsonPropertyName("type")] string FullName = ""
);
