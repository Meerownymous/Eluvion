using Eluvion.Misc;

namespace Eluvion.Refusal;

/// <summary>Refusal because this person may not do what the wish asks for, with the reason for the caller.</summary>
public readonly struct Forbidden(string reason) : IRefusal
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Forbidden() : this("")
    { }

    public object Content() =>
        new GivenContent<string>(reason)
            .Value();

    public override string ToString() => $"{nameof(Forbidden)} {{ {reason} }}";
}

/// <summary>Refusal because this person may not do what the wish asks for, with the reason as a record for the caller.</summary>
public readonly struct Forbidden<T>(T reason) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Forbidden() : this(
        new NoNull<T>(() => default)
            .Value()
    )
    { }

    public object Content() =>
        new GivenContent<T>(reason)
            .Value();

    public override string ToString() => $"{nameof(Forbidden)} {{ {reason} }}";
}
