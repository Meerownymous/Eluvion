using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>The deletion of the timeline, its posts left out.</summary>
public sealed class TimelinePostsAsDeleted() : CraftEnvelope<TimelinePosts, Deleted>(gone =>
    new Deleted(gone.TimelineId)
);
