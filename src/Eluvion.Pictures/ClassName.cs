namespace Eluvion.Pictures;

/// <summary>The name of the class of the given object, read from the object, for nothing else knows the class behind a step.</summary>
public sealed class ClassName(object named)
{
    /// <summary>The full name of the class with what it is of: <c>Eluvion.Craft.AsCraft`2[System.Int32,System.Int32]</c>.</summary>
    public string Text() =>
        // the one place the pictures ask an object for its type: they write the name down and decide nothing by it,
        // and nothing but the object knows the class behind a step it hands on (see Watching A Run in the design guide)
#pragma warning disable STRICT1022
        named.GetType()
#pragma warning restore STRICT1022
            .ToString();

    /// <summary>The full name of the class without what it is of: <c>Eluvion.Craft.AsCraft</c>.</summary>
    public string Full() =>
        Text()
            .Split('`')[0];

    /// <summary>The name of the class alone: <c>AsCraft</c>.</summary>
    public string Short() =>
        new TypeText(
            Text()
        ).Bare();
}
