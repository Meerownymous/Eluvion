namespace Eluvion.Refusal;

/// <summary>Refusal because the wish no longer fits the data, with the reason for the caller.</summary>
public readonly struct Conflict(string reason) : IRefusal
{
    /// <summary>Refusal because somebody else changed the data in the meantime.</summary>
    public Conflict() : this("Somebody else changed the data in the meantime.")
    { }

    public object Content() => reason;

    public override string ToString() => $"{nameof(Conflict)} {{ {reason} }}";
}

/// <summary>Refusal because the wish no longer fits the data, with the reason as a record for the caller.</summary>
public readonly struct Conflict<T>(T reason) : IRefusal where T : notnull
{
    public object Content() => reason;

    public override string ToString() => $"{nameof(Conflict)} {{ {reason} }}";
}
