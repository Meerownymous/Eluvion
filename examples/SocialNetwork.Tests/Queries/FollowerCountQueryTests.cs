using Apia.StandIn;
using SocialNetwork.SocialGraph.UseCases.Follows;
using SocialNetwork.SocialGraph.UseCases.Follows.CountByMember;
using SocialNetwork.Tests.StandIn;
using Xunit;

namespace SocialNetwork.Tests.Queries;

public sealed class FollowerCountQueryTests
{
    [Fact]
    public void AnswersNoWarp()
    {
        Assert.True(
            new FollowerCountQuery(Guid.NewGuid())
                .Result(
                    new FollowerCountWarp(),
                    new StandInMemory(new BlueprintIdentity())
                        .Recall(),
                    new EntityScopes<Follow>(_ => true)
                ).Match(_ => false, none => true)
        );
    }
}
