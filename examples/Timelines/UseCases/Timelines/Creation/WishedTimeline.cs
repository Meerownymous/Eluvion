using Eluvion.Seed;

namespace Timelines.UseCases.Timelines.Creation;

/// <summary>The new timeline the wish asks for, under an id of its own for every yield.</summary>
public sealed class WishedTimeline(TimelineCreation.Wish wish) : SeedEnvelope<Timeline>(() =>
    Task.FromResult(
        new Timeline(Guid.NewGuid(), wish.OwnerId, wish.Title)
    )
);
