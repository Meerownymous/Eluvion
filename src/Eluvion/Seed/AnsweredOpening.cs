namespace Eluvion.Seed;

/// <summary>A seed to open on a section, holding the answer to the outcome the section settles into.</summary>
public sealed class AnsweredOpening<TOutcome, TAnswer>(ICraft<TOutcome, TAnswer> answer)
    : IOpening<ISection<TOutcome, TOutcome>, ISeed<TAnswer>>
{
    public ISeed<TAnswer> Opened(ISection<TOutcome, TOutcome> origin, IExtending extending) =>
        origin.Settled()
            .Craft(answer);
}
