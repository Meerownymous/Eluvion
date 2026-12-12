using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>
/// A generic value that writes nothing of its own, written by its name and its types: what it writes is the text of
/// its type, Timelines.Photos.AsBlob`1[Timelines.Photos.Photo], and it is written AsBlob&lt;Photo&gt;.
/// </summary>
public sealed class GenericLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new[] { $"{value}" }
            .Where(text => Regex.IsMatch(text, @"^[^\s\[]*`\d+[^\s\[]*\[\S*[^\[\s]\]$"))
            .Select(text =>
                new TypeText(text)
                    .Named()
            );
}
