using Eluvion.Trigger;

namespace Eluvion.Reversible;

/// <summary>Section still being built, which runs the steps added so far.</summary>
public sealed class GatheredReversible<TOrigin, T>(
    IEffect<ReversalFailure<TOrigin>> failureBucket,
    Func<TOrigin, CancellationToken, Task<IReachedValue<T>>> originAsReachedValue
) : IReversible<TOrigin, T>
{
    public IReversible<TOrigin, T> Effect(IEffect<T> effect) => Effect(effect, new Kept<T>());

    public IReversible<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        new GatheredReversible<TOrigin, T>(
            failureBucket,
            async (origin, cancel) =>
            {
                var reached = await originAsReachedValue(origin, cancel);
                var taken = new TriggerLink(new Taken<TOrigin, T>(failureBucket, origin, reversal, reached.Value()), reached.Reversal());
                try
                {
                    await effect.Act(reached.Value(), cancel);
                    cancel.ThrowIfCancellationRequested();
                }
                catch
                {
                    await taken.Fire();
                    throw;
                }
                return new AsReachedValue<T>(reached.Value(), taken);
            }
        );

    public IReversible<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new GatheredReversible<TOrigin, TNext>(
            failureBucket,
            async (origin, cancel) =>
            {
                var reached = await originAsReachedValue(origin, cancel);
                try
                {
                    var crafted = await craft.Yield(reached.Value(), cancel);
                    cancel.ThrowIfCancellationRequested();
                    return new AsReachedValue<TNext>(crafted, reached.Reversal());
                }
                catch
                {
                    await reached.Reversal()
                        .Fire();
                    throw;
                }
            }
        );

    public ICraft<TOrigin, T> Settled() => new Settled<TOrigin, T>(originAsReachedValue);
}
