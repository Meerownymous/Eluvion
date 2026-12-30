using Apia.Identity;

namespace Timelines.UseCases.Posts;

/// <summary>Identity of a post, which is its own id.</summary>
public sealed class PostIdentity() : IdentityEnvelope<Post>(entity => entity.PostId);
