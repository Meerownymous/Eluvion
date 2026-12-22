using System.Text.Json.Serialization;

namespace Eluvion.Pictures.Tool;

/// <summary>A use case as its class makes it: its rings from the seed outwards, its calls, reversible section, outcomes, namespace and summary.</summary>
public sealed record Chain(
    IReadOnlyList<Ring> Rings,
    IReadOnlyList<MemberCall> Calls,
    IReadOnlyList<int> Section,
    IReadOnlyList<string> Yields,
    string Namespace = "",
    string Summary = ""
);

/// <summary>A ring of a use case as the pages read it: its name, kind, code and docs, what else it has, and its step.</summary>
public sealed record Ring(
    [property: JsonPropertyName("n")] string Name,
    [property: JsonPropertyName("k")] string Kind,
    [property: JsonPropertyName("c")] string Code,
    [property: JsonPropertyName("doc")] Doc Doc,
    [property: JsonPropertyName("bdoc")] Doc BackDoc,
    [property: JsonPropertyName("if")] IReadOnlyList<Condition> Conditions,
    [property: JsonPropertyName("br")] IReadOnlyList<string> Branches,
    [property: JsonPropertyName("src")] IReadOnlyList<Touch> Touches,
    [property: JsonPropertyName("parts")] IReadOnlyList<Part> Parts,
    // the run tells of the fact, the page reads none
    [property: JsonIgnore] Condition Fact,
    [property: JsonPropertyName("step")] string Step = "",
    [property: JsonPropertyName("back")] string Back = "",
    [property: JsonPropertyName("after")] string After = ""
)
{
    /// <summary>A ring of which no more is told than its name, its kind and its code.</summary>
    public Ring(string name, string kind, string code) : this(name, kind, code, new Doc(), new Doc(), [], [], [], [], new Condition(""))
    { }
}

/// <summary>The doc of a class: the head of its declaration, and the words of its summary, both empty where it has none.</summary>
public sealed record Doc(
    [property: JsonPropertyName("sig")] string Sig = "",
    [property: JsonPropertyName("txt")] string Txt = ""
);

/// <summary>A parameter of a use case a ring takes, what the ring does with it, and whether it is the memory.</summary>
public sealed record Touch(
    [property: JsonPropertyName("p")] string Parameter,
    [property: JsonPropertyName("how")] string How,
    [property: JsonPropertyName("mem")] bool Memory
);

/// <summary>A parameter a seed is built from, as it is declared, with the fields of its record where the sources hold one.</summary>
public sealed record Part(
    [property: JsonPropertyName("p")] string Parameter,
    [property: JsonPropertyName("t")] string ClassName,
    // A seed built from a record of no fields shows that it has none.
    [property: JsonPropertyName("f"), JsonIgnore(Condition = JsonIgnoreCondition.Never)] IReadOnlyList<string> Fields
);

/// <summary>A condition that a chain holds its value against: its name, the value it answers with, and its doc.</summary>
public sealed record Condition(
    [property: JsonPropertyName("n")] string Name,
    [property: JsonPropertyName("y")] string Answer = "",
    [property: JsonPropertyName("txt")] string Txt = ""
);
