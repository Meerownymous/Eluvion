namespace Eluvion.Pictures;

/// <summary>Label that shortens the class in the given label to its namespace and name, without its arguments: <c>Eluvion.Craft.AsCraft</c>.</summary>
public sealed class QualifiedLabel(ILabel inner) : LabelEnvelope(value =>
    inner.Written(value)
        .Select(text => text.Split('`')[0])
)
{
    /// <summary>Label with the namespace and name of the value's class.</summary>
    public QualifiedLabel() : this(new ClassLabel())
    { }
}
