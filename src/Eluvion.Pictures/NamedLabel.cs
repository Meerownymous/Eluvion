using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>Label that shortens the class in the given label to its name with its arguments: <c>OptEmpty&lt;OneOf&lt;Post, NoSuchPost&gt;&gt;</c>.</summary>
public sealed class NamedLabel(ILabel inner) : LabelEnvelope(value =>
    inner.Written(value)
        .Select(Named)
)
{
    /// <summary>Label with the name of the value's class and its arguments.</summary>
    public NamedLabel() : this(new ClassLabel())
    { }

    private static string Named(string text) =>
        new ClassArguments(text)
            .Any()
                ? $"{Bare(text)}<{string.Join(", ", new ClassArguments(text).Select(Named))}>{ArrayBrackets(text)}"
                : $"{Bare(text)}{ArrayBrackets(text)}";

    private static string Bare(string text) =>
        new BareLabel(new VerbatimTextLabel())
            .Written(text)
            .First();

    private static string ArrayBrackets(string text) =>
        Regex.Match(text, @"(?:\[\])*$")
            .Value;
}
