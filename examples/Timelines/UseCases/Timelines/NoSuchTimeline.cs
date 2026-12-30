namespace Timelines.UseCases.Timelines;

/// <summary>Outcome when the person has no such timeline.</summary>
public readonly record struct NoSuchTimeline(Guid TimelineId);
