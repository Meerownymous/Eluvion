using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>Timelines sorted by title, and by id if two have the same title.</summary>
public sealed class TimelinesByTitle() : CraftEnvelope<IEnumerable<Timeline>, IReadOnlyList<Timeline>>(timelines =>
    timelines.OrderBy(timeline => timeline.Title)
        .ThenBy(timeline => timeline.TimelineId)
        .ToList()
);
