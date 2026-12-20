namespace Eluvion.Pictures;

/// <summary>
/// The name of the class of the given object, read from the object at run time: a step, a use case and an exception
/// reach a picture as an object, and the name of their class is known only from the object itself.
/// </summary>
public sealed class ClassName(object named)
{
    /// <summary>The full name of the class, its type arguments included: Eluvion.Craft.AsCraft`2[System.Int32,System.Int32].</summary>
    public string Text() =>
        // the one place the pictures ask an object for its type: they write the name down and decide nothing by it,
        // and nothing but the object knows the class behind a step it hands on (see Watching A Run in the design guide)
#pragma warning disable STRICT1022
        named.GetType()
#pragma warning restore STRICT1022
            .ToString();

    /// <summary>The full name of the class, its type parameters left off: Eluvion.Craft.AsCraft.</summary>
    public string Full() =>
        Text()
            .Split('`')[0];

    /// <summary>The name of the class alone: AsCraft.</summary>
    public string Short() =>
        new TypeText(
            Text()
        )
            .Bare();
}
