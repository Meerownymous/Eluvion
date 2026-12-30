namespace Apia.Memory.Branch.Commit;

/// <summary>Question whose answer changed, identified by the printed form of its query.</summary>
public sealed record ChangedAnswer(string Query);
