using Timelines.UseCases.Timelines;
using Xunit;

namespace Timelines.Tests.StandIn;

public sealed class BlueprintIdentityTests
{
    [Fact]
    public void StatesTheIdOfATimeline()
    {
        var timeline = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        Assert.Equal(
            timeline.TimelineId,
            new BlueprintIdentity()
                .Statement()
                .Compile()(timeline)
        );
    }
}
