using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>A finished section whose value is the outcome already.</summary>
public sealed class SettledSeed<TOutcome>(ISection<TOutcome, TOutcome> section) : SeedEnvelope<TOutcome>(
    section.Settled(
        new AsCraft<TOutcome, TOutcome>(outcome => outcome)
    )
);
