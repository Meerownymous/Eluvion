namespace Eluvion.Watch;

/// <summary>
/// One deed of a step in a watched run, with its value: an exception where the step threw, an empty text for a trigger.
/// </summary>
public sealed record Passage(object Step, Deed Deed, object Value);
