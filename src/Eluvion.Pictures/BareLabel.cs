using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>A value written by the bare name of the class the given label writes, without namespace, outer classes and arguments: <c>OptEmpty</c>.</summary>
public sealed class BareLabel(ILabel inner) : ILabel
{
    /// <summary>A value written by the bare name of its class.</summary>
    public BareLabel() : this(new ClassLabel())
    { }

    public IEnumerable<string> Written(object? value) =>
        inner.Written(value)
            .Select(Bare);

    // the name ahead of the brackets, without the classes around it and the count of its arguments
    private static string Bare(string text) =>
        Regex.Replace(
            text.Split('[')[0]
                .Split('.', '+')[^1],
            @"`\d+$",
            ""
        );
}
