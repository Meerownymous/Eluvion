namespace Eluvion.Pictures;

/// <summary>A value written by the namespace and name of the class the given label writes, without its arguments: <c>Eluvion.Craft.AsCraft</c>.</summary>
public sealed class QualifiedLabel(ILabel inner) : ILabel
{
    /// <summary>A value written by the namespace and name of its class.</summary>
    public QualifiedLabel() : this(new ClassLabel())
    { }

    public IEnumerable<string> Written(object? value) =>
        inner.Written(value)
            .Select(text => text.Split('`')[0]);
}
