using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>A value written by the bare name of the class the given label writes, without namespace, outer classes and arguments: <c>OptEmpty</c>.</summary>
public sealed class BareLabel(ILabel inner) : ILabel
{
    /// <summary>A value written by the bare name of its class.</summary>
    public BareLabel() : this(new ClassLabel())
    { }

    public IEnumerable<string> Written(object value) =>
        inner.Written(value)
            .Select(InnermostName);

    private static string InnermostName(string text) =>
        Regex.Replace(
            text.Split('[')[0]
                .Split('.', '+')[^1],
            @"`\d+$",
            ""
        );
}
