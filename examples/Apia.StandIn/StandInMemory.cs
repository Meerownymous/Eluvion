using Apia.Memory;
using Apia.Memory.Branch;
using Apia.Memory.Scope;

namespace Apia.StandIn;

/// <summary>A memory for tests, kept in the process, whose commits always succeed.</summary>
/// <remarks>
/// It plays a backend of Apia, as far as a use case reads, stages and commits. The given function plays the blueprint
/// and names the id each entity is kept under.
/// </remarks>
public sealed class StandInMemory(
    Dictionary<(Type, Guid), object> kept,
    Func<object, Guid> entityAsId,
    IReadOnlyList<IScopes> scopes
) : IMemory
{
    /// <summary>An empty memory that keeps each entity under the id the given function names.</summary>
    public StandInMemory(Func<object, Guid> entityAsId) : this(new(), entityAsId, []) { }

    public IRecall Recall() => new StandInRecall(() => kept, scopes);

    public IMemorizing Memorizing() => new StandInMemorizing(kept, entityAsId, scopes);

    public IMemory Scoped(IScopes given) => new StandInMemory(kept, entityAsId, [.. scopes, given]);
}
