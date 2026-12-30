namespace Apia.Memory.Branch.Commit;

/// <summary>Entity that changed, identified by its class and its id.</summary>
public sealed record Changed(Type Entity, Guid Id);
