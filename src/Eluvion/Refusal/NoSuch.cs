namespace Eluvion.Refusal;

/// <summary>Refusal because nothing has the name that the wish asks for.</summary>
public readonly struct NoSuch(string name) : IRefusal
{
    public object Content() => name;

    public override string ToString() => $"{nameof(NoSuch)} {{ {name} }}";
}

/// <summary>Refusal because nothing has the id or the key that the wish asks for.</summary>
public readonly struct NoSuch<T>(T name) : IRefusal where T : notnull
{
    public object Content() => name;

    public override string ToString() => $"{nameof(NoSuch)} {{ {name} }}";
}
