using Eluvion.Pictures;
using Timelines.Tests.Scenarios;
using Apia.Test.Shared.Seeding;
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
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Scenario(
            new Seed<Timeline>(new Timeline(Guid.NewGuid(), owner, "Travel")),
            new Seed<Timeline>(new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Garden")),
            new Seed<Timeline>(new Timeline(Guid.NewGuid(), owner, "Recipes"))
        ).Plant(memory);
        Assert.Equal(
            ["Recipes", "Travel"],
            (await new TimelinesByOwner(new(owner), memory.Recall()).Pictured("Lists the timelines of the person by title").Yield()).Select(timeline => timeline.Title)
        );
    }
}
