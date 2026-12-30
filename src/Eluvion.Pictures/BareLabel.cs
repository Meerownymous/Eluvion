using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>Label that shortens the class in the given label to its bare name, without namespace, outer classes and arguments: <c>OptEmpty</c>.</summary>
public sealed class BareLabel(ILabel inner) : ILabel
{
    /// <summary>Label with the bare name of the value's class.</summary>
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
