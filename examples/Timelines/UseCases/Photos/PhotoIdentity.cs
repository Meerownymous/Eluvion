using Apia.Identity;

namespace Timelines.UseCases.Photos;

/// <summary>The identity of a photo: the place it sits at in its post.</summary>
public sealed class PhotoIdentity() : IdentityEnvelope<Photo>(photo =>
    new PhotoPlaceIdentity().Of(new PhotoPlace(photo.PostId, photo.Position))
);
