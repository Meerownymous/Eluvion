namespace Timelines.UseCases.Photos;

/// <summary>Where a photo sits: the post it belongs to and its position among the post's photos, from nought.</summary>
public sealed record PhotoPlace(Guid PostId, int Position);
