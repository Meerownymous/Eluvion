namespace Eluvion.Refusal;

/// <summary>Refusal of a wish that breaks a rule, with the reason for the caller.</summary>
public readonly struct Unacceptable(string reason) : IRefusal
{
    public object Content() => reason;

    public override string ToString() => $"{nameof(Unacceptable)} {{ {reason} }}";
}

/// <summary>Refusal of a wish that breaks a rule, with the reason as a record for the caller.</summary>
public readonly struct Unacceptable<T>(T reason) : IRefusal where T : notnull
{
    public object Content() => reason;

    public override string ToString() => $"{nameof(Unacceptable)} {{ {reason} }}";
}
