using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>Label that names what a collection holds, based on the class in the given label, or "value" if that doesn't tell.</summary>
public sealed class HeldLabel(ILabel inner) : ILabel
{
    /// <summary>Label that names what a collection holds, based on its class.</summary>
    public HeldLabel() : this(new ClassLabel())
    { }

    public IEnumerable<string> Written(object value) =>
        inner.Written(value)
            .Select(Held);

    private static string Held(string text) =>
        ArrayBrackets(text).Length > 0
            ? Bare(text)
            : new ClassArguments(text)
                .Select(argument => $"{Bare(argument)}{ArrayBrackets(argument)}")
                .DefaultIfEmpty("value")
                .Last();

    private static string Bare(string text) =>
        new BareLabel(new VerbatimTextLabel())
            .Written(text)
            .First();

    private static string ArrayBrackets(string text) =>
        Regex.Match(text, @"(?:\[\])*$")
            .Value;
}
