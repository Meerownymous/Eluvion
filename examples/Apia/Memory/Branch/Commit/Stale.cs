namespace Apia.Memory.Branch.Commit;

/// <summary>
/// Outcome of a commit that wrote nothing, where <c>Changes</c> lists each entity read that has a new version, and
/// <c>Answers</c> each question whose answer changed.
/// </summary>
public sealed record Stale(IReadOnlyCollection<Changed> Changes, IReadOnlyCollection<ChangedAnswer> Answers)
{
    /// <summary>Outcome that only lists entities.</summary>
    public Stale(IReadOnlyCollection<Changed> changes) : this(changes, Array.Empty<ChangedAnswer>())
    {
    }
}
