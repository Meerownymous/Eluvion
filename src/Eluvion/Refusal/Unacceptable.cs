namespace Eluvion.Refusal;

/// <summary>Refusal of a wish that breaks a rule, with the reason for the caller.</summary>
public sealed record Unacceptable(string Reason) : IRefusal;

/// <summary>Refusal of a wish that breaks a rule, with the reason as a record for the caller.</summary>
public sealed record Unacceptable<T>(T Reason) : IRefusal where T : notnull;
