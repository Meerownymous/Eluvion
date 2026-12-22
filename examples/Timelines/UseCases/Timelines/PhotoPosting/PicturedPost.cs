using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>A post with the id of each of its photos, in the order of its pictures.</summary>
public sealed record PicturedPost(Post Post, IReadOnlyList<Guid> AttachmentIds);
