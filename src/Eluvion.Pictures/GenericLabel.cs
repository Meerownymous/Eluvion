namespace Eluvion.Pictures;

/// <summary>
/// A generic value that writes nothing of its own, written by its name and its types: what it writes is the full name
/// of its class, Timelines.Photos.AsBlob`1[Timelines.Photos.Photo], and it is written AsBlob&lt;Photo&gt;.
/// </summary>
public sealed class GenericLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<object>()
            .Select(given =>
                new ClassName(given)
                    .Text()
            )
            .Where(text => text == $"{value}" && text.Contains('`'))
            .Select(text =>
                new TypeText(text)
                    .Named()
            );
}
