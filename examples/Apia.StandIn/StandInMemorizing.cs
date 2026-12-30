using Apia.Identity;
using Apia.Memory.Branch;
using Apia.Memory.Scope;

namespace Apia.StandIn;

/// <summary>Changing side of a stand-in memory, whose branches write into the given entries.</summary>
public sealed class StandInMemorizing(
    Dictionary<(Type, Guid), object> kept,
    IIdentity<object> identity,
    IReadOnlyList<IScopes> scopes
) : IMemorizing
{
    public IBranch NewBranch() => new StandInBranch(kept, identity, scopes);
}
