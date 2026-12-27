namespace Eluvion.Seed;

/// <summary>A seed with one of two reactions to its value, the one the condition picks at every yield.</summary>
public sealed class BranchSeed<T> : SeedEnvelope<T>
{
    /// <summary>A seed with one of two effects applied to its value.</summary>
    public BranchSeed(ISeed<T> origin, Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse) : base(
        origin.Opened(
            new EffectBranchOpening<T>(condition, onTrue, onFalse)
        )
    )
    { }

    /// <summary>A seed with one of two triggers fired after yielding.</summary>
    public BranchSeed(ISeed<T> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse) : base(
        origin.Opened(
            new TriggerBranchOpening<T>(condition, onTrue, onFalse)
        )
    )
    { }
}

/// <summary>A seed with its value crafted by one of two crafts, the one the condition picks at every yield.</summary>
public sealed class BranchSeed<T, TCrafted> : SeedEnvelope<TCrafted>
{
    /// <summary>A seed with its value crafted by one of two crafts.</summary>
    public BranchSeed(ISeed<T> origin, Func<bool> condition, ICraft<T, TCrafted> onTrue, ICraft<T, TCrafted> onFalse) : base(
        origin.Opened(
            new CraftBranchOpening<T, TCrafted>(condition, onTrue, onFalse)
        )
    )
    { }
}
