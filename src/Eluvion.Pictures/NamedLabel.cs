using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>A value written by the name of the class the given label writes, with its arguments: <c>OptEmpty&lt;OneOf&lt;Post, NoSuchPost&gt;&gt;</c>.</summary>
public sealed class NamedLabel(ILabel inner) : ILabel
{
    /// <summary>A value written by the name of its class, with its arguments.</summary>
    public NamedLabel() : this(new ClassLabel())
    { }

    public IEnumerable<string> Written(object? value) =>
        inner.Written(value)
            .Select(Named);

    private static string Named(string text) =>
        new ClassArguments(text)
            .Any()
                ? $"{Bare(text)}<{string.Join(", ", new ClassArguments(text).Select(Named))}>{Array(text)}"
                : $"{Bare(text)}{Array(text)}";

    private static string Bare(string text) =>
        new BareLabel(new VerbatimTextLabel())
            .Written(text)
            .First();

    // the brackets of an array behind the class
    private static string Array(string text) =>
        Regex.Match(text, @"(?:\[\])*$")
            .Value;
}
