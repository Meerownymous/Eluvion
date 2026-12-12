using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>
/// The given text of a type, as a type writes itself: its full name, the number of its type parameters behind a
/// backtick, its type arguments in brackets, and a pair of brackets for an array, as in
/// Tonga.Optional.OptEmpty`1[OneOf.OneOf`2[Blog.Post,Blog.NoSuchPost]] or Blog.Post[].
/// </summary>
public sealed class TypeText(string text)
{
    private static readonly Regex PARTS = new(@"^(?<name>[^\[]+?)(?:`\d+)?(?:\[(?<of>.+?)\])?(?<array>(?:\[\])*)$");

    /// <summary>The type as a picture writes it, by its name and its types: OptEmpty&lt;OneOf&lt;Post, NoSuchPost&gt;&gt;.</summary>
    public string Named() =>
        Of().Count == 0
            ? $"{Bare()}{Array()}"
            : $"{Bare()}<{string.Join(", ", Of().Select(type => new TypeText(type).Named()))}>{Array()}";

    /// <summary>The name of the type alone, its namespace, the types it is nested in and its type arguments left off: OptEmpty.</summary>
    public string Bare() =>
        Regex.Replace(
            PARTS.Match(text)
                .Groups["name"].Value
                .Split('.', '+')[^1],
            @"`\d+$",
            ""
        );

    /// <summary>
    /// What a collection of this type holds, by its name: the type of an array's items, or the last type argument,
    /// which is what a list holds and what a projection yields; a value where the text tells nothing of the kind.
    /// </summary>
    public string Held() =>
        Array().Length > 0
            ? Bare()
            : Of()
                .Select(type => $"{new TypeText(type).Bare()}{new TypeText(type).Array()}")
                .DefaultIfEmpty("value")
                .Last();

    // the type arguments, each as the text of its type, the commas inside one left alone
    private List<string> Of()
    {
        var of = PARTS.Match(text)
            .Groups["of"].Value;
        var arguments = new List<string>();
        var depth = 0;
        var start = 0;
        for (var at = 0; at < of.Length; at++)
        {
            if (of[at] == '[') depth++;
            if (of[at] == ']') depth--;
            if (of[at] != ',' || depth > 0) continue;
            arguments.Add(of[start..at]);
            start = at + 1;
        }
        if (of.Length > 0) arguments.Add(of[start..]);
        return arguments;
    }

    private string Array() =>
        PARTS.Match(text)
            .Groups["array"].Value;
}
