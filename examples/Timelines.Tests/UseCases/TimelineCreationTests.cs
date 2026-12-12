using Eluvion.Pictures;
using Apia.StandIn;
using Apia;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Timelines;
using Timelines.UseCases.Timelines.Creation;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class TimelineCreationTests
{
    [Fact]
    public async Task KeepsTheTimelineUnderItsTitle()
    {
        var memory = new StandInMemory(TimelinesIds.Of);
        var owner = Guid.NewGuid();
        await new TimelineCreation(new(owner, "Travel"), memory.Branches().Branch()).Pictured("Keeps the timeline under its title").Yield();
        Assert.Equal(["Travel"], await memory.Matching<Timeline>(timeline => timeline.OwnerId == owner).Select(timeline => timeline.Title).ToListAsync());
    }

    [Fact]
    public async Task IsUnacceptableWithoutATitle()
        => Assert.True(
            (await new TimelineCreation(new(Guid.NewGuid(), "  "), new StandInMemory(TimelinesIds.Of).Branches().Branch()).Pictured("Is unacceptable without a title").Yield()).IsT1
        );

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
        => Assert.True(
            (await new TimelineCreation(new(Guid.NewGuid(), "Travel"), new StaleBranches(new StandInMemory(TimelinesIds.Of).Branches()).Branch()).Pictured("Is stale where the commit is stale").Yield()).IsT2
        );

    [Fact]
    public async Task WritesNothingWhenRefused()
    {
        var memory = new StandInMemory(TimelinesIds.Of);
        await new TimelineCreation(new(Guid.NewGuid(), ""), memory.Branches().Branch()).Pictured("Writes nothing when refused").Yield();
        Assert.Empty(await memory.All<Timeline>().ToListAsync());
    }
}
