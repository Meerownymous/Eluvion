using Apia.Identity;
using Apia.Memory;
using Apia.Memory.Branch;
using Apia.Memory.Scope;

namespace Apia.StandIn;

/// <summary>A memory for tests, kept in the process, that plays a backend of Apia and commits every branch.</summary>
public sealed class StandInMemory(
    Dictionary<(Type, Guid), object> kept,
    IIdentity<object> identity,
    IReadOnlyList<IScopes> scopes
) : IMemory
{
    /// <summary>An empty memory that keeps each entity under the id the given identity names.</summary>
    public StandInMemory(IIdentity<object> identity) : this(new(), identity, []) { }

    public IRecall Recall() => new StandInRecall(() => kept, scopes);

    public IMemorizing Memorizing() => new StandInMemorizing(kept, identity, scopes);

    public IMemory Scoped(IScopes given) => new StandInMemory(kept, identity, [.. scopes, given]);
}
