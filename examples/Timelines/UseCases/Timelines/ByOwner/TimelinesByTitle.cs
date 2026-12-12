using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>The timelines in the order of their titles, two of one title in the order of their ids.</summary>
public sealed class TimelinesByTitle() : CraftEnvelope<IEnumerable<Timeline>, IReadOnlyList<Timeline>>(timelines =>
    timelines.OrderBy(timeline => timeline.Title)
        .ThenBy(timeline => timeline.TimelineId)
        .ToList()
);
