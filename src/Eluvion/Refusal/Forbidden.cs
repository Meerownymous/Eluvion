namespace Eluvion.Refusal;

/// <summary>Refusal because this person may not do what the wish asks for, with the reason for the caller.</summary>
public sealed record Forbidden(string Reason) : IRefusal;

/// <summary>Refusal because this person may not do what the wish asks for, with the reason as a record for the caller.</summary>
public sealed record Forbidden<T>(T Reason) : IRefusal where T : notnull;
