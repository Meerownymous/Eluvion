namespace Eluvion.Refusal;

/// <summary>Refusal because the wish no longer fits the data, with the reason for the caller.</summary>
public sealed record Conflict(string Reason) : IRefusal
{
    /// <summary>Refusal because somebody else changed the data in the meantime.</summary>
    public Conflict() : this("Somebody else changed the data in the meantime.")
    { }
}

/// <summary>Refusal because the wish no longer fits the data, with the reason as a record for the caller.</summary>
public sealed record Conflict<T>(T Reason) : IRefusal where T : notnull;
