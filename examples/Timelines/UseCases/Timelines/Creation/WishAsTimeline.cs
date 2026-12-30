using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.Creation;

/// <summary>Timeline that the wish asks for, with a new id at every yield.</summary>
public sealed class WishAsTimeline() : CraftEnvelope<TimelineCreation.Wish, Timeline>(wish =>
    new Timeline(Guid.NewGuid(), wish.OwnerId, wish.Title)
);
