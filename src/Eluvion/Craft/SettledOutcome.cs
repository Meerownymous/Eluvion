namespace Eluvion.Craft;

/// <summary>The outcome itself, as it came.</summary>
public sealed class SettledOutcome<TOutcome>() : CraftEnvelope<TOutcome, TOutcome>(outcome => outcome)
{ }
