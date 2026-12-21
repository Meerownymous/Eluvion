namespace Eluvion.Pictures;

/// <summary>Any value, written as .NET writes its class, with what it is of: <c>Eluvion.Craft.AsCraft`2[System.Int32,System.Int32]</c>.</summary>
public sealed class ClassLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<object>()
            .Select(named =>
                // the one place the pictures ask an object for its type: they write the name down and decide nothing by it,
                // and nothing but the object knows the class behind a step it hands on (see the exceptions of this repo in AGENTS.md)
#pragma warning disable STRICT1022
                named.GetType()
#pragma warning restore STRICT1022
                    .ToString()
            );
}
