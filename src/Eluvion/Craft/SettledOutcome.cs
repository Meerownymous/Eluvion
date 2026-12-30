namespace Eluvion.Craft;

/// <summary>Outcome, passed on as it is.</summary>
public sealed class SettledOutcome<TOutcome>() : CraftEnvelope<TOutcome, TOutcome>(outcome => outcome)
{ }
