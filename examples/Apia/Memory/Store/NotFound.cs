namespace Apia.Memory.Store;

/// <summary>Answer for an <c>Id</c> that has no entity.</summary>
public readonly record struct NotFound(Guid Id);
