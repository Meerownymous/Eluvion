namespace Apia.Memory.Branch.Commit;

/// <summary>
/// Outcome of a commit that wrote everything, where <c>Changes</c> lists every entity it saved or removed.
/// </summary>
public sealed record Committed(IReadOnlyCollection<Changed> Changes);
