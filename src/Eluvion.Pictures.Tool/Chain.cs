using System.Text.Json.Serialization;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// A use case as its class makes it: its rings from the seed outwards, every class its chain makes, where a section
/// that takes itself back begins and ends, and every value it can yield.
/// </summary>
public sealed record Chain(
    IReadOnlyList<Ring> Rings,
    IReadOnlyList<string> Uses,
    IReadOnlyList<int> Section,
    IReadOnlyList<string> Yields
);

/// <summary>
/// A ring of a use case as the pages read it: its name, its kind and its code, the step a run passes it as, its doc,
/// what takes it back, the conditions it is verified against, the branches it picks between, what it takes from
/// outside the use case, what a seed is built from, the code that ends a section behind it, and the branch a run
/// picked. What a ring does not have is left out.
/// </summary>
public sealed record Ring(
    [property: JsonPropertyName("n")] string Name,
    [property: JsonPropertyName("k")] string Kind,
    [property: JsonPropertyName("c")] string Code,
    [property: JsonPropertyName("step")] string? Step = null,
    [property: JsonPropertyName("doc")] Doc? Doc = null,
    [property: JsonPropertyName("back")] string? Back = null,
    [property: JsonPropertyName("bdoc")] Doc? BackDoc = null,
    [property: JsonPropertyName("if")] IReadOnlyList<Condition>? Conditions = null,
    [property: JsonPropertyName("br")] IReadOnlyList<string>? Branches = null,
    [property: JsonPropertyName("src")] IReadOnlyList<Touch>? Touches = null,
    [property: JsonPropertyName("parts")] IReadOnlyList<Part>? Parts = null,
    [property: JsonPropertyName("after")] string? After = null,
    [property: JsonPropertyName("pick")] int? Pick = null
);

/// <summary>The doc of a class: the head of its declaration, and the words of its summary.</summary>
public sealed record Doc(
    [property: JsonPropertyName("sig")] string Sig,
    [property: JsonPropertyName("txt")] string Txt
);

/// <summary>A parameter of a use case a ring takes, what the ring does with it, and whether it is the memory.</summary>
public sealed record Touch(
    [property: JsonPropertyName("p")] string Parameter,
    [property: JsonPropertyName("how")] string How,
    [property: JsonPropertyName("mem")] bool Memory
);

/// <summary>A parameter a seed is built from, its type, and the fields of that type where it is a record of the sources.</summary>
public sealed record Part(
    [property: JsonPropertyName("p")] string Parameter,
    [property: JsonPropertyName("t")] string Type,
    [property: JsonPropertyName("f")] IReadOnlyList<string> Fields
);

/// <summary>A condition a use case is verified against: its name, the value it answers with, and its doc.</summary>
public sealed record Condition(
    [property: JsonPropertyName("n")] string Name,
    [property: JsonPropertyName("y")] string? Answer = null,
    [property: JsonPropertyName("txt")] string? Txt = null
);
