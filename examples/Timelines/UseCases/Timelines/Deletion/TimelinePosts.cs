namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Id of a timeline, with the ids of all posts in it.</summary>
public sealed record TimelinePosts(Guid TimelineId, IReadOnlyCollection<Guid> PostIds);
