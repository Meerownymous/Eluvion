using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.Creation;

/// <summary>The new timeline the wish asks for, under an id of its own for every yield.</summary>
public sealed class WishAsTimeline() : CraftEnvelope<TimelineCreation.Wish, Timeline>(wish =>
    new Timeline(Guid.NewGuid(), wish.OwnerId, wish.Title)
);
