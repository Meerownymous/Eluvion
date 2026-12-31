namespace Eluvion.Refusal;

/// <summary>Refusal because this person may not do what the wish asks for, with the reason for the caller.</summary>
public readonly struct Forbidden(string reason) : IRefusal
{
    public object Content() => reason;

    public override string ToString() => $"{nameof(Forbidden)} {{ {reason} }}";
}

/// <summary>Refusal because this person may not do what the wish asks for, with the reason as a record for the caller.</summary>
public readonly struct Forbidden<T>(T reason) : IRefusal where T : notnull
{
    public object Content() => reason;

    public override string ToString() => $"{nameof(Forbidden)} {{ {reason} }}";
}
