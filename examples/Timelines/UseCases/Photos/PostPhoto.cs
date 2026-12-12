namespace Timelines.UseCases.Photos;

/// <summary>
/// That a photo belongs to a post, at a position among its photos from nought. Kept beside the photo, because a photo
/// is a blob, which Apia reads by its id alone, and this is what a post's photos are found by.
/// </summary>
public sealed record PostPhoto(Guid PhotoId, Guid PostId, int Position);
