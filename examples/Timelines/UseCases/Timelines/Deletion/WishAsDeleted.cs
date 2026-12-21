using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>The deletion the wish asks for, naming its timeline.</summary>
public sealed class WishAsDeleted() : CraftEnvelope<TimelineDeletion.Wish, Deleted>(wish =>
    new Deleted(wish.TimelineId)
);
