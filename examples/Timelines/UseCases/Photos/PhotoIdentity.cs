using Apia.Identity;

namespace Timelines.UseCases.Photos;

/// <summary>The identity of a photo: its own id.</summary>
public sealed class PhotoIdentity() : IdentityEnvelope<Photo>(photo => photo.PhotoId);
