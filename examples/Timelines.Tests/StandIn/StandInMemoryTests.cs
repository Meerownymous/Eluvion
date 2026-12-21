using Apia;
using Apia.StandIn;
using Apia.Test.Shared.Seeding;
using Timelines.UseCases.Timelines;
using Xunit;

namespace Timelines.Tests.StandIn;

public sealed class StandInMemoryTests
{
    [Fact]
    public async Task ReadsNoTimelineOutsideItsScopes()
    {
        var owner = Guid.NewGuid();
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Scenario(
            new Seed<Timeline>(
                new Timeline(Guid.NewGuid(), owner, "Travel")
            ),
            new Seed<Timeline>(
                new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Garden")
            )
        )
            .Plant(memory);
        Assert.Equal(
            ["Travel"],
            await memory.Scoped(
                new EntityScopes<Timeline>(timeline => timeline.OwnerId == owner)
            )
                .All<Timeline>()
                .Select(timeline => timeline.Title)
                .ToListAsync()
        );
    }

    [Fact]
    public async Task RefusesToSaveATimelineOutsideItsScopes()
    {
        var owner = Guid.NewGuid();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            new StandInMemory(TimelinesIds.Of)
                .Scoped(
                    new EntityScopes<Timeline>(timeline => timeline.OwnerId == owner)
                )
                .Memorizing()
                .NewBranch()
                .Save(
                    new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Garden")
                )
        );
    }

    [Fact]
    public void GivesTheIdItsIdentityGivesTheEntity()
    {
        var timeline = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        Assert.Equal(
            timeline.TimelineId,
            new StandInMemory(TimelinesIds.Of)
                .Memorizing()
                .NewBranch()
                .Id(timeline)
        );
    }
}
