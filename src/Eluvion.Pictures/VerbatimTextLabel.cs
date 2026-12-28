namespace Eluvion.Pictures;

/// <summary>A text, written as it stands.</summary>
public sealed class VerbatimTextLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
#pragma warning disable STRICT1022
        value is string text ? [text] : [];
#pragma warning restore STRICT1022
}
