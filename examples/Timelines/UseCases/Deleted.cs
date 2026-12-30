namespace Timelines.UseCases;

/// <summary>Outcome of a successful deletion, with the id of what is gone.</summary>
public readonly record struct Deleted(Guid Id);
