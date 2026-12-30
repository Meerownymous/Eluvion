namespace Eluvion.Pictures;

/// <summary>Label for a text that makes it readable and doesn't count its characters as a collection.</summary>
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
