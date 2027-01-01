using Eluvion.Misc;

namespace Eluvion.Refusal;

/// <summary>Refusal because the wish no longer fits the data, with the reason for the caller.</summary>
public readonly struct Conflict(string reason) : IRefusal
{
    /// <summary>Refusal without a reason, whose content is the empty text.</summary>
    public Conflict() : this("")
    { }

    public object Content() =>
        new GivenContent<string>(reason)
            .Value();

    public override string ToString() => $"{nameof(Conflict)} {{ {reason} }}";
}

/// <summary>Refusal because the wish no longer fits the data, with the reason as a record for the caller.</summary>
public readonly struct Conflict<T>(T reason) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Conflict() : this(
        new NoNull<T>(() => default)
            .Value()
    )
    { }

    public object Content() =>
        new GivenContent<T>(reason)
            .Value();

    public override string ToString() => $"{nameof(Conflict)} {{ {reason} }}";
}
