namespace Eluvion.Reversible;

/// <summary>A section made from the given failure effect, which its failed reversals are reported to.</summary>
public sealed class AsReversible<TOrigin>(IEffect<ReversalFailure<TOrigin>> failureEffect) : IReversible<TOrigin, TOrigin>
{
    private readonly IReversible<TOrigin, TOrigin> gathered =
        new ReversibleSection<TOrigin, TOrigin>(failureEffect, (entered, _) => Task.FromResult(entered));

    public IReversible<TOrigin, TOrigin> Effect(IEffect<TOrigin> fire) => gathered.Effect(fire);

    public IReversible<TOrigin, TOrigin> Effect(IEffect<TOrigin> fire, IEffect<TOrigin> reversal) =>
        gathered.Effect(fire, reversal);

    public IReversible<TOrigin, TNext> Craft<TNext>(ICraft<TOrigin, TNext> craft) => gathered.Craft(craft);

    public ICraft<TOrigin, TOrigin> Settled() => gathered.Settled();
}
