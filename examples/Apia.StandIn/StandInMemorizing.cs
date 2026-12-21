using Apia.Memory.Branch;
using Apia.Memory.Scope;

namespace Apia.StandIn;

/// <summary>The changing side of a stand-in memory, whose branches write into the given entries.</summary>
public sealed class StandInMemorizing(
    Dictionary<(Type, Guid), object> kept,
    Func<object, Guid> entityAsId,
    IReadOnlyList<IScopes> scopes
) : IMemorizing
{
    public IBranch NewBranch() => new StandInBranch(kept, entityAsId, scopes);
}
