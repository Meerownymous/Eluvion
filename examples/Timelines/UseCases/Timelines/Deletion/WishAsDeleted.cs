using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Deletion that the wish asks for, with the id of what will be gone.</summary>
public sealed class WishAsDeleted() : CraftEnvelope<TimelineDeletion.Wish, Deleted>(wish =>
    new Deleted(wish.TimelineId)
);
