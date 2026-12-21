using Apia;
using Apia.StandIn;
using Apia.StandIn.Seeding;
using Timelines.UseCases.Timelines;
using Xunit;

namespace Timelines.Tests.StandIn;

public sealed class StandInMemoryTests
{
    [Fact]
    public async Task ReadsNoTimelineOutsideItsScopes()
    {
        var owner = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new Seed<Timeline>(
                new Timeline(Guid.NewGuid(), owner, "Travel")
            ),
            new Seed<Timeline>(
                new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Garden")
            )
        ).Plant(memory);
        Assert.Equal(
            ["Travel"],
            await memory.Scoped(
                new EntityScopes<Timeline>(timeline => timeline.OwnerId == owner)
            ).Entities<Timeline>()
                .All()
                .Select(timeline => timeline.Title)
                .ToListAsync()
        );
    }

    [Fact]
    public async Task RefusesToSaveATimelineOutsideItsScopes()
    {
        var owner = Guid.NewGuid();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            new StandInMemory(new BlueprintIdentity())
                .Scoped(
                    new EntityScopes<Timeline>(timeline => timeline.OwnerId == owner)
                ).Memorizing()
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
            new StandInMemory(new BlueprintIdentity())
                .Memorizing()
                .NewBranch()
                .Id(timeline)
        );
    }

    [Fact]
    public void StatesTheIdItsIdentityGivesTheEntity()
    {
        var timeline = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        Assert.Equal(
            timeline.TimelineId,
            new BlueprintIdentity()
                .Statement()
                .Compile()(timeline)
        );
    }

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
