namespace Timelines.UseCases.Photos;

/// <summary>The outcome that the person has no photo at the position of the post.</summary>
public readonly record struct NoSuchPhoto(Guid PostId, int Position);
