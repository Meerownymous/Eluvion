using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>A collection written by what the class the given label writes holds: an array's item, its last argument, or a value where neither tells.</summary>
public sealed class HeldLabel(ILabel inner) : ILabel
{
    /// <summary>A collection written by what its class holds.</summary>
    public HeldLabel() : this(new ClassLabel())
    { }

    public IEnumerable<string> Written(object? value) =>
        inner.Written(value)
            .Select(Held);

    private static string Held(string text) =>
        Array(text).Length > 0
            ? Bare(text)
            : new ClassArguments(text)
                .Select(argument => $"{Bare(argument)}{Array(argument)}")
                .DefaultIfEmpty("value")
                .Last();

    private static string Bare(string text) =>
        new BareLabel(new VerbatimTextLabel())
            .Written(text)
            .First();

    // the brackets of an array behind the class
    private static string Array(string text) =>
        Regex.Match(text, @"(?:\[\])*$")
            .Value;
}
