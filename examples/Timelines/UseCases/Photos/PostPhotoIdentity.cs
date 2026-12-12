using Apia.Identity;

namespace Timelines.UseCases.Photos;

/// <summary>The identity of a post's photo: the id of the photo.</summary>
public sealed class PostPhotoIdentity() : IdentityEnvelope<PostPhoto>(entity => entity.PhotoId);
