using Apia.StandIn;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Posts.SharedQueries;
using Xunit;

namespace Timelines.Tests.Queries;

public sealed class PostsByTimelineQueryTests
{
    [Fact]
    public void AnswersNoWarp()
    {
        Assert.True(
            new PostsByTimelineQuery(Guid.NewGuid())
                .Results(
                    new PostsByContentWarp(),
                    new StandInMemory(new BlueprintIdentity())
                        .Recall(),
                    new EntityScopes<Post>(_ => true)
                ).Match(_ => false, none => true)
        );
    }
}
