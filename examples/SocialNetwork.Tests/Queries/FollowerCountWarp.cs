using Apia.Memory;
using Apia.Memory.Scope;
using Apia.Query;

namespace SocialNetwork.Tests.Queries;

/// <summary>Warp for a member's number of followers that always answers zero.</summary>
public sealed class FollowerCountWarp : IProjectionWarp<Guid, int>
{
    public Task<int> Result(Guid terms, IRecall recall, IScopes scopes) => Task.FromResult(0);
}
