using Apia.StandIn;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Timelines;
using Timelines.UseCases.Timelines.ByOwner;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class TimelinesByOwnerTests
{
    [Fact]
    public async Task ListsTheTimelinesOfThePersonByTitle()
    {
        var owner = Guid.NewGuid();
        var memory = await new StandInMemory(TimelinesIds.Of).With(
            new Timeline(Guid.NewGuid(), owner, "Travel"),
            new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Garden"),
            new Timeline(Guid.NewGuid(), owner, "Recipes")
        );
        Assert.Equal(
            ["Recipes", "Travel"],
            (await new TimelinesByOwner(new(owner), memory.Recall()).Yield()).Select(timeline => timeline.Title)
        );
    }
}
