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
/// A ring of a use case as the pages read it: its name, kind, code and step, and what else it has; what it lacks is left out.
/// </summary>
public sealed record Ring(
    [property: JsonPropertyName("n")] string Name,
    [property: JsonPropertyName("k")] string Kind,
    [property: JsonPropertyName("c")] string Code,
    [property: JsonPropertyName("step")] string Step,
    [property: JsonPropertyName("doc")] Doc Doc
)
{
    /// <summary>A ring without a doc, a run passing it as the given step or else by its name.</summary>
    public Ring(string Name, string Kind, string Code, string Step = "") : this(Name, Kind, Code, Step, new Doc())
    { }

    /// <summary>A ring with the given doc, a run passing it by its name.</summary>
    public Ring(string Name, string Kind, string Code, Doc Doc) : this(Name, Kind, Code, "", Doc)
    { }

    /// <summary>The effect that takes the ring back.</summary>
    [JsonPropertyName("back")]
    public string Back { get; init; } = "";

    /// <summary>The doc of the effect that takes the ring back.</summary>
    [JsonPropertyName("bdoc")]
    public Doc BackDoc { get; init; } = new();

    /// <summary>The conditions the ring verifies its value against.</summary>
    [JsonPropertyName("if")]
    public IReadOnlyList<Condition> Conditions { get; init; } = [];

    /// <summary>The branches the ring picks between.</summary>
    [JsonPropertyName("br")]
    public IReadOnlyList<string> Branches { get; init; } = [];

    /// <summary>What the ring takes from outside its use case.</summary>
    [JsonPropertyName("src")]
    public IReadOnlyList<Touch> Touches { get; init; } = [];

    /// <summary>What a seed is built from.</summary>
    [JsonPropertyName("parts")]
    public IReadOnlyList<Part> Parts { get; init; } = [];

    /// <summary>The code that ends a section behind the ring.</summary>
    [JsonPropertyName("after")]
    public string After { get; init; } = "";
}

/// <summary>The doc of a class: the head of its declaration, and the words of its summary.</summary>
public sealed record Doc(
    [property: JsonPropertyName("sig")] string Sig,
    [property: JsonPropertyName("txt")] string Txt
)
{
    /// <summary>The doc of a class that has none.</summary>
    public Doc() : this("", "")
    { }
}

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
    // A seed built from a record of no fields shows that it has none.
    [property: JsonPropertyName("f"), JsonIgnore(Condition = JsonIgnoreCondition.Never)] IReadOnlyList<string> Fields
);

/// <summary>A condition a use case is verified against: its name, the value it answers with, and its doc.</summary>
public sealed record Condition(
    [property: JsonPropertyName("n")] string Name,
    [property: JsonPropertyName("y")] string Answer = "",
    [property: JsonPropertyName("txt")] string Txt = ""
);
