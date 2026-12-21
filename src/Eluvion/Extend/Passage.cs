namespace Eluvion.Extend;

/// <summary>
/// One deed of a step in a recorded run, with its value: an exception where the step threw, an empty text for a trigger.
/// </summary>
public sealed record Passage(Type Step, Deed Deed, object Value);
