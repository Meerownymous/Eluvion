using Eluvion.Misc;

namespace Eluvion.Refusal;

/// <summary>Refusal because nothing has the name that the wish asks for.</summary>
public readonly struct NoSuch(string name) : IRefusal
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public NoSuch() : this("")
    { }

    public object Content() =>
        new GivenContent<string>(name)
            .Value();

    public override string ToString() => $"{nameof(NoSuch)} {{ {name} }}";
}

/// <summary>Refusal because nothing has the id or the key that the wish asks for.</summary>
public readonly struct NoSuch<T>(T name) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public NoSuch() : this(
        new NoNull<T>(() => default)
            .Value()
    )
    { }

    public object Content() =>
        new GivenContent<T>(name)
            .Value();

    public override string ToString() => $"{nameof(NoSuch)} {{ {name} }}";
}
