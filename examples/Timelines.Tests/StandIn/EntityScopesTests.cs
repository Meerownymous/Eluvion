using Apia.StandIn;
using Timelines.UseCases.Timelines;
using Xunit;

namespace Timelines.Tests.StandIn;

public sealed class EntityScopesTests
{
    [Fact]
    public void StatesTheConditionOfItsScopes()
    {
        var owner = Guid.NewGuid();
        Assert.True(
            new EntityScopes<Timeline>(timeline => timeline.OwnerId == owner)
                .Scope<Timeline>()
                .Match(
                    scope =>
                        scope.Condition()
                            .Match(
                                condition =>
                                    condition.Compile()(
                                        new Timeline(Guid.NewGuid(), owner, "Travel")
                                    ),
                                _ => false
                            ),
                    _ => false
                )
        );
    }
}
