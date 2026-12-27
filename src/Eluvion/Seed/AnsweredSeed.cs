namespace Eluvion.Seed;

/// <summary>A seed with its outcome answered.</summary>
public sealed class AnsweredSeed<TOutcome, TAnswer>(ISeed<TOutcome> origin, ICraft<TOutcome, TAnswer> answer) : SeedEnvelope<TAnswer>(
    origin.Craft(answer)
)
{
    /// <summary>A finished section with its outcome answered.</summary>
    public AnsweredSeed(ISection<TOutcome, TOutcome> section, ICraft<TOutcome, TAnswer> answer) : this(new SettledSeed<TOutcome>(section), answer)
    { }
}
