namespace Eluvion.Pictures;

/// <summary>A text, written as itself made readable; a text holds characters, but it is not counted.</summary>
public sealed class TextLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<string>()
            .SelectMany(
                new ReadableLabel().Written
            );
}
