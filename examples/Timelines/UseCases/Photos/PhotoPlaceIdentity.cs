using Apia.Identity;

namespace Timelines.UseCases.Photos;

/// <summary>The identity of the photo at a place, one for each post and position.</summary>
public sealed class PhotoPlaceIdentity() : IdentityEnvelope<PhotoPlace>(place =>
    new BytesIdentity()
        .Of([..place.PostId.ToByteArray(), ..BitConverter.GetBytes(place.Position)])
);
