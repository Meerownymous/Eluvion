using Apia.Memory;
using Apia.Memory.Scope;
using Apia.Query;

namespace SocialNetwork.Tests.Queries;

/// <summary>A warp to the number of followers of the given member, which counts none.</summary>
public sealed class FollowerCountWarp : IProjectionWarp<Guid, int>
{
    public Task<int> Result(Guid terms, IRecall recall, IScopes scopes) => Task.FromResult(0);
}
