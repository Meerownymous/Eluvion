namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>A timeline by its id, with the id of every post in it.</summary>
public sealed record TimelinePosts(Guid TimelineId, IReadOnlyCollection<Guid> PostIds);
