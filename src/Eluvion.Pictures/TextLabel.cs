namespace Eluvion.Pictures;

/// <summary>A text, written as itself made readable; a text holds characters, but it is not counted.</summary>
public sealed class TextLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        // A recorded value comes as an object, and its class alone tells what it is.
#pragma warning disable STRICT1022
        value is string text
#pragma warning restore STRICT1022
            ? new ReadableLabel()
                .Written(text)
            : [];
}
