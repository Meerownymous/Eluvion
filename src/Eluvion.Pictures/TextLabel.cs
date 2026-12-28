namespace Eluvion.Pictures;

/// <summary>A text, written as itself made readable; a text holds characters, but it is not counted.</summary>
public sealed class TextLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
#pragma warning disable SNIP1022_ClassQuestion
        value is string text
#pragma warning restore SNIP1022_ClassQuestion
            ? new ReadableLabel()
                .Written(text)
            : [];
}
