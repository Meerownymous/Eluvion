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
        using var picture = new Pictured("Keeps the timeline under its title");
        await new TimelineCreation(
            new(owner, "Travel"),
            memory.Memorizing()
                .NewBranch()
        )
            .Yield();
        Assert.Equal(
            ["Travel"],
            await memory.Matching<Timeline>(timeline => timeline.OwnerId == owner)
                .Select(timeline => timeline.Title)
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsUnacceptableWithoutATitle()
    {
        using var picture = new Pictured("Is unacceptable without a title");
        Assert.True(
            (await new TimelineCreation(
                new(Guid.NewGuid(), "  "),
                new StandInMemory(TimelinesIds.Of)
                    .Memorizing()
                    .NewBranch()
            )
                .Yield()
            ).IsT1
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        using var picture = new Pictured("Is stale where the commit is stale");
        Assert.True(
            (await new TimelineCreation(
                new(Guid.NewGuid(), "Travel"),
                new StaleAnsweringMemorizing(
                    new StandInMemory(TimelinesIds.Of)
                        .Memorizing()
                )
                    .NewBranch()
            )
                .Yield()
            ).IsT2
        );
    }

    [Fact]
    public async Task WritesNothingWhenRefused()
    {
        var memory = new StandInMemory(TimelinesIds.Of);
        using var picture = new Pictured("Writes nothing when refused");
        await new TimelineCreation(
            new(Guid.NewGuid(), ""),
            memory.Memorizing()
                .NewBranch()
        )
            .Yield();
        Assert.Empty(
            await memory.All<Timeline>()
                .ToListAsync()
        );
    }
}
