using Eluvion.Misc;

namespace Eluvion.Refusal;

/// <summary>Refusal of a wish that breaks a rule, with the reason for the caller.</summary>
public readonly struct Unacceptable(string reason) : IRefusal
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Unacceptable() : this("")
    { }

    public object Content() =>
        new GivenContent<string>(reason)
            .Value();

    public override string ToString() => $"{nameof(Unacceptable)} {{ {reason} }}";
}

/// <summary>Refusal of a wish that breaks a rule, with the reason as a record for the caller.</summary>
public readonly struct Unacceptable<T>(T reason) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Unacceptable() : this(
        new NoNull<T>(() => default)
            .Value()
    )
    { }

    public object Content() =>
        new GivenContent<T>(reason)
            .Value();

    public override string ToString() => $"{nameof(Unacceptable)} {{ {reason} }}";
}
