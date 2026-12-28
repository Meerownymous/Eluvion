namespace Eluvion.Pictures;

/// <summary>Any value, written by its class as the given function writes the class: <c>Eluvion.Craft.AsCraft`2[System.Int32,System.Int32]</c> where none is given.</summary>
public sealed class ClassLabel(Func<Type, string> classAsText) : ILabel
{
    /// <summary>Any value, written as .NET writes its class.</summary>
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
