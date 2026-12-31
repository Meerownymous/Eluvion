namespace Eluvion.Refusal;

/// <summary>Refusal because nothing has the name that the wish asks for.</summary>
public sealed record NoSuch(string Name);

/// <summary>Refusal because nothing has the id or the key that the wish asks for.</summary>
public sealed record NoSuch<T>(T Name) where T : notnull;
