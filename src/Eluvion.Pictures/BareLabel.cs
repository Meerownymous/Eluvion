using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>A class as .NET writes it, written by its name alone, without its namespace, the classes around it and what it is of: <c>OptEmpty</c>.</summary>
public sealed class BareLabel : ILabel
{
    private const string NAME = @"^(?<name>[^\[]+?)(?:`\d+)?(?:\[.+?\])?(?:\[\])*$";

    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<string>()
            .Select(text =>
                Regex.Replace(
                    Regex.Match(text, NAME)
                        .Groups["name"].Value
                        .Split('.', '+')[^1],
                    @"`\d+$",
                    ""
                )
            );
}
