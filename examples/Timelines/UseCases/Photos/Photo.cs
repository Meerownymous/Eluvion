namespace Timelines.UseCases.Photos;

/// <summary>The details of a picture: its own id, and the media type of its raw data.</summary>
public sealed record Photo(Guid PhotoId, string MediaType);
