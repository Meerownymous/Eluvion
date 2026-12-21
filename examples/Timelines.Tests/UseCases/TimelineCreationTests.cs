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
        var memory = new StandInMemory(new BlueprintIdentity());
        var owner = Guid.NewGuid();
        using var picture = new Pictured("Keeps the timeline under its title");
        await new TimelineCreation(
            new(owner, "Travel"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Equal(
            ["Travel"],
            await memory.Entities<Timeline>()
                .Matching(timeline => timeline.OwnerId == owner)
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
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                unacceptable => true,
                _ => false
            )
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
                    new StandInMemory(new BlueprintIdentity())
                        .Memorizing()
                ).NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                stale => true
            )
        );
    }

    [Fact]
    public async Task WritesNothingWhenRefused()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        using var picture = new Pictured("Writes nothing when refused");
        await new TimelineCreation(
            new(Guid.NewGuid(), ""),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Empty(
            await memory.Entities<Timeline>()
                .All()
                .ToListAsync()
        );
    }
}
