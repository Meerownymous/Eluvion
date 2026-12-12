namespace Timelines.UseCases.Photos;

/// <summary>The details of a picture: the post it belongs to, its position among the post's photos, and the media type of its raw data.</summary>
public sealed record Photo(Guid PostId, int Position, string MediaType);
