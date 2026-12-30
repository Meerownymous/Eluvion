namespace Eluvion.Seed;

/// <summary>Seed to open on a section, with the answer to that section's outcome.</summary>
public sealed class AnsweredOpening<TOutcome, TAnswer>(ICraft<TOutcome, TAnswer> answer)
    : IOpening<ISection<TOutcome, TOutcome>, ISeed<TAnswer>>
{
    public ISeed<TAnswer> Opened(ISection<TOutcome, TOutcome> origin, IExtending extending) =>
        origin.Settled()
            .Craft(answer);
}
