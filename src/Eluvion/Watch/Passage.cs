namespace Eluvion.Watch;

/// <summary>
/// One deed of a step in a recorded run, with its value: an exception where the step threw, an empty text for a trigger.
/// </summary>
/// <param name="Step">The text of the step: its class, unless it overrides ToString.</param>
/// <param name="Deed">What the step did.</param>
/// <param name="Value">What it did that with.</param>
public sealed record Passage(string Step, Deed Deed, object Value);
