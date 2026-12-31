using System.Text.Json.Serialization;

namespace Eluvion.Pictures.Tool;

/// <summary>Use case as its class defines it: its rings from the seed outwards, its calls, reversible section, outcomes, namespace and summary.</summary>
public sealed record Chain(
    IReadOnlyList<Ring> Rings,
    IReadOnlyList<MemberCall> Calls,
    IReadOnlyList<int> Section,
    IReadOnlyList<string> Yields,
    string Namespace = "",
    string Summary = ""
);

/// <summary>Ring of a use case as the pages read it: its name, kind, code, docs, step and further details.</summary>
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
    [property: JsonIgnore] NamedDoc Handed,
    [property: JsonPropertyName("step")] string Step = "",
    [property: JsonPropertyName("back")] string Back = "",
    [property: JsonPropertyName("after")] string After = ""
)
{
    /// <summary>Ring with only a name, a kind and its code.</summary>
    public Ring(string name, string kind, string code) : this(name, kind, code, new Doc(), new Doc(), [], [], [], [], new NamedDoc(""))
    { }
}

/// <summary>Doc of a class, made of its declaration's head and its summary, which are both empty if the class has no doc.</summary>
public sealed record Doc(
    [property: JsonPropertyName("sig")] string Sig = "",
    [property: JsonPropertyName("txt")] string Txt = ""
);

/// <summary>Parameter of a use case that a ring takes, with what the ring does with it and whether it is the memory.</summary>
public sealed record Touch(
    [property: JsonPropertyName("p")] string Parameter,
    [property: JsonPropertyName("how")] string How,
    [property: JsonPropertyName("mem")] bool Memory
);

/// <summary>Parameter that a seed is built from, as declared, with the fields of its record if the sources have one.</summary>
public sealed record Part(
    [property: JsonPropertyName("p")] string Parameter,
    [property: JsonPropertyName("t")] string ClassName,
    [property: JsonPropertyName("f"), JsonIgnore(Condition = JsonIgnoreCondition.Never)] IReadOnlyList<string> Fields
);

/// <summary>Condition that a chain checks its value against, with its name, the value it answers with and its doc.</summary>
public sealed record Condition(
    [property: JsonPropertyName("n")] string Name,
    [property: JsonPropertyName("y")] string Answer = "",
    [property: JsonPropertyName("txt")] string Txt = ""
);

/// <summary>Name of a class with the summary of its doc, which is empty if the class has none.</summary>
public sealed record NamedDoc(string Name, string Txt = "");
