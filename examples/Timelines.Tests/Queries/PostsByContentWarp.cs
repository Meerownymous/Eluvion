using Apia.Memory;
using Apia.Memory.Scope;
using Apia.Query;
using Timelines.UseCases.Posts;

namespace Timelines.Tests.Queries;

/// <summary>A warp to the posts that hold the given content, which finds none.</summary>
public sealed class PostsByContentWarp : IAggregateWarp<string, Post>
{
    public IAsyncEnumerable<Post> Results(string terms, IRecall recall, IScopes scopes) =>
        AsyncEnumerable.Empty<Post>();
}
