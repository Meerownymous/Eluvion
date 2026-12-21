using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>The given name of a class as .NET writes it, with what it is of in brackets: <c>Tonga.Optional.OptEmpty`1[Blog.Post]</c> or <c>Blog.Post[]</c>.</summary>
public sealed class TypeText(string text)
{
    private const string PARTS = @"^(?<name>[^\[]+?)(?:`\d+)?(?:\[(?<of>.+?)\])?(?<array>(?:\[\])*)$";

    /// <summary>The class as a picture writes it, by its name and what it is of: <c>OptEmpty&lt;OneOf&lt;Post, NoSuchPost&gt;&gt;</c>.</summary>
    public string Named() =>
        Of().Count == 0
            ? $"{Bare()}{Array()}"
            : $"{Bare()}<{string.Join(", ", Of().Select(argument => new TypeText(argument).Named()))}>{Array()}";

    /// <summary>The name of the class alone, without its namespace, the classes it is nested in and what it is of: <c>OptEmpty</c>.</summary>
    public string Bare() =>
        Regex.Replace(
            Regex.Match(text, PARTS)
                .Groups["name"].Value
                .Split('.', '+')[^1],
            @"`\d+$",
            ""
        );

    /// <summary>What a collection of this class holds: the item of an array, its last argument otherwise, and a value where the text tells nothing.</summary>
    public string Held() =>
        Array().Length > 0
            ? Bare()
            : Of()
                .Select(argument => $"{new TypeText(argument).Bare()}{new TypeText(argument).Array()}")
                .DefaultIfEmpty("value")
                .Last();

    // the type arguments, each as the text of its type, the commas inside one left alone
    private List<string> Of()
    {
        var of = Regex.Match(text, PARTS)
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
        Regex.Match(text, PARTS)
            .Groups["array"].Value;
}
