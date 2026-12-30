using Apia.Memory;
using Apia.Memory.Scope;
using Apia.Query;
using Timelines.UseCases.Posts;

namespace Timelines.Tests.Queries;

/// <summary>Warp for the posts with the given content that never finds any.</summary>
public sealed class PostsByContentWarp : IAggregateWarp<string, Post>
{
    public IAsyncEnumerable<Post> Results(string terms, IRecall recall, IScopes scopes) =>
        AsyncEnumerable.Empty<Post>();
}
