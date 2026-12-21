using Eluvion.UseCase;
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
        await new TimelineCreation(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Keeps the timeline under its title")
            .Yield(new(owner, "Travel"));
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
        Assert.True(
            (await new TimelineCreation(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Pictured("Is unacceptable without a title")
                .Yield(new(Guid.NewGuid(), "  "))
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
        Assert.True(
            (await new TimelineCreation(
                new StaleAnsweringMemorizing(
                    new StandInMemory(new BlueprintIdentity())
                        .Memorizing()
                ).NewBranch()
            ).Pictured("Is stale where the commit is stale")
                .Yield(new(Guid.NewGuid(), "Travel"))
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
        await new TimelineCreation(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Writes nothing when refused")
            .Yield(new(Guid.NewGuid(), ""));
        Assert.Empty(
            await memory.Entities<Timeline>()
                .All()
                .ToListAsync()
        );
    }
}
