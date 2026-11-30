namespace Eluvion.Reversible;

/// <summary>A section under construction, running the steps gathered so far.</summary>
internal sealed class ReversibleSection<TOrigin, T>(
    IEffect<ReversalFailure<TOrigin>> failureEffect,
    Func<TOrigin, Ledger, Task<T>> forward
) : IReversible<TOrigin, T>
{
    public IReversible<TOrigin, T> Effect(IEffect<T> fire) => Effect(fire, new Kept<T>());

    public IReversible<TOrigin, T> Effect(IEffect<T> fire, IEffect<T> reversal) =>
        new ReversibleSection<TOrigin, T>(failureEffect, async (origin, ledger) =>
        {
            var value = await forward(origin, ledger);
            ledger.Note(() => reversal.Fire(value));
            await fire.Fire(value);
            return value;
        });

    public IReversible<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new ReversibleSection<TOrigin, TNext>(failureEffect, async (origin, ledger) =>
            await craft.Yield(await forward(origin, ledger)));

    public ICraft<TOrigin, T> Settled() => new Settled<TOrigin, T>(failureEffect, forward);
}
