namespace Eluvion.Pictures;

/// <summary>A text, written as it stands.</summary>
public sealed class VerbatimTextLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
#pragma warning disable SNIP1022_ClassQuestion
        value is string text ? [text] : [];
#pragma warning restore SNIP1022_ClassQuestion
}
