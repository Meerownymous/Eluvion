namespace Timelines.UseCases.Photos;

/// <summary>That a photo belongs to a post, at a position among its photos from nought.</summary>
/// <remarks>
/// It is kept beside the photo, for Apia reads a blob by its id alone, and a post's photos are found through it.
/// </remarks>
public sealed record PostPhoto(Guid PhotoId, Guid PostId, int Position);
