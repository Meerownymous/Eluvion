namespace Eluvion.Pictures;

/// <summary>A generic value that writes nothing of its own, written by the name of its class and what it is of: <c>AsBlob&lt;Photo&gt;</c>.</summary>
public sealed class GenericLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new ClassLabel()
            .Written(value)
            .Where(text => text == $"{value}" && text.Contains('`'))
            .SelectMany(
                new NamedLabel(new VerbatimTextLabel()).Written
            );
}
