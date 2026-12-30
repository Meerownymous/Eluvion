namespace Eluvion.Pictures;

/// <summary>Label for a text that leaves it unchanged.</summary>
public sealed class VerbatimTextLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
#pragma warning disable SNIP1022_ClassQuestion
        value is string text ? [text] : [];
#pragma warning restore SNIP1022_ClassQuestion
}
