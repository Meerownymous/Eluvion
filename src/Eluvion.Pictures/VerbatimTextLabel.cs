namespace Eluvion.Pictures;

/// <summary>A text, written as it stands.</summary>
public sealed class VerbatimTextLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<string>();
}
