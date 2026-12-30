namespace Eluvion.Pictures;

/// <summary>Label for any value with the name that the function gives its class, by default <c>Eluvion.Craft.AsCraft`2[System.Int32,System.Int32]</c>.</summary>
public sealed class ClassLabel(Func<Type, string> classAsText) : ILabel
{
    /// <summary>Label for any value with the name of its class as .NET writes it.</summary>
    public ClassLabel() : this(named => named.ToString())
    { }

    public IEnumerable<string> Written(object value) =>
        new[] { value }
            .OfType<object>()
            .Select(named =>
#pragma warning disable SNIP1022_ClassQuestion
                classAsText(named.GetType())
#pragma warning restore SNIP1022_ClassQuestion
            );
}
