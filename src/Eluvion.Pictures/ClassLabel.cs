namespace Eluvion.Pictures;

/// <summary>Any value, written by its class as the given function writes the class: <c>Eluvion.Craft.AsCraft`2[System.Int32,System.Int32]</c> where none is given.</summary>
public sealed class ClassLabel(Func<Type, string> classAsText) : ILabel
{
    /// <summary>Any value, written as .NET writes its class.</summary>
    public ClassLabel() : this(named => named.ToString())
    { }

    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<object>()
            .Select(named =>
                // the one place the pictures ask an object for its type: they write the name down and decide nothing by it,
                // and nothing but the object knows the class behind a step it hands on (see the exceptions of this repo in AGENTS.md)
#pragma warning disable STRICT1022
                classAsText(named.GetType())
#pragma warning restore STRICT1022
            );
}
