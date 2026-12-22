namespace Timelines.UseCases.Photos;

/// <summary>That a photo belongs to a post, at a position among its photos from nought.</summary>
public sealed record PostPhoto(Guid PhotoId, Guid PostId, int Position);
