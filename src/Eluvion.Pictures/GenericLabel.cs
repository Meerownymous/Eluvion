namespace Eluvion.Pictures;

/// <summary>Label for a generic value without a text of its own, with the name of its class and its arguments: <c>AsBlob&lt;Photo&gt;</c>.</summary>
public sealed class GenericLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
        new ClassLabel()
            .Written(value)
            .Where(text => text == $"{value}" && text.Contains('`'))
            .SelectMany(new NamedLabel(new VerbatimTextLabel()).Written);
}
