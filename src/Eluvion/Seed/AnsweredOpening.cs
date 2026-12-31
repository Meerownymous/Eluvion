using Eluvion.Opening;

namespace Eluvion.Seed;

/// <summary>Seed to open on a section, with the answer to that section's outcome.</summary>
public sealed class AnsweredOpening<TOutcome, TAnswer>(ICraft<TOutcome, TAnswer> answer)
    : OpeningEnvelope<ISection<TOutcome, TOutcome>, ISeed<TAnswer>>((origin, _) =>
        origin.Settled()
            .Craft(answer)
    );
