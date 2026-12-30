using Apia.Identity;
using Apia.Memory;
using Apia.Memory.Branch;
using Apia.Memory.Scope;

namespace Apia.StandIn;

/// <summary>In-process memory for tests that stands in for an Apia backend and commits every branch.</summary>
public sealed class StandInMemory(
    Dictionary<(Type, Guid), object> kept,
    IIdentity<object> identity,
    IReadOnlyList<IScopes> scopes
) : IMemory
{
    /// <summary>Empty memory that stores each entity under the id its identity gives.</summary>
    public StandInMemory(IIdentity<object> identity) : this(new(), identity, []) { }

    public IRecall Recall() => new StandInRecall(() => kept, scopes);

    public IMemorizing Memorizing() => new StandInMemorizing(kept, identity, scopes);

    public IMemory Scoped(IScopes given) => new StandInMemory(kept, identity, [.. scopes, given]);
}
