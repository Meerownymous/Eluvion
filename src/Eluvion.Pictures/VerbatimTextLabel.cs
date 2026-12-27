namespace Eluvion.Pictures;

/// <summary>A text, written as it stands.</summary>
public sealed class VerbatimTextLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        // A recorded value comes as an object, and its class alone tells what it is.
#pragma warning disable STRICT1022
        value is string text ? [text] : [];
#pragma warning restore STRICT1022
}
