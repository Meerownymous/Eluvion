using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>A seed holding the outcome of a section whose value is that outcome already.</summary>
public sealed class SettledSeed<TOutcome>(ISection<TOutcome, TOutcome> section) : SeedEnvelope<TOutcome>(
    section.Settled(
        new AsCraft<TOutcome, TOutcome>(outcome => outcome)
    )
);
