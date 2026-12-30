using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Deletion of the timeline, without its posts.</summary>
public sealed class TimelinePostsAsDeleted() : CraftEnvelope<TimelinePosts, Deleted>(gone =>
    new Deleted(gone.TimelineId)
);
