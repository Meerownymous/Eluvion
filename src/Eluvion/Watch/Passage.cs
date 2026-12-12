namespace Eluvion.Watch;

/// <summary>
/// One deed of one step in a watched run, with the value it was done with: the exception where the
/// step threw, and an empty text where a trigger fired, for a trigger has no value.
/// </summary>
public sealed record Passage(object Step, Deed Deed, object Value);
