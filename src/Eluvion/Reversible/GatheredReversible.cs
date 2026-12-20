using Eluvion.Trigger;

namespace Eluvion.Reversible;

/// <summary>A section under construction, running the steps gathered so far.</summary>
public sealed class GatheredReversible<TOrigin, T>(
    IEffect<ReversalFailure<TOrigin>> failureEffect,
    Func<TOrigin, Task<IReachedValue<T>>> originAsReachedValue
) : IReversible<TOrigin, T>
{
    public IReversible<TOrigin, T> Effect(IEffect<T> effect) => Effect(effect, new Kept<T>());

    public IReversible<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        new GatheredReversible<TOrigin, T>(
            failureEffect,
            async origin =>
            {
                var reached = await originAsReachedValue(origin);
                var taken = new TriggerLink(
                    new Taken<TOrigin, T>(failureEffect, origin, reversal, reached.Value()),
                    reached.Reversal()
                );
                try
                {
                    await effect.Act(reached.Value());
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
            failureEffect,
            async origin =>
            {
                var reached = await originAsReachedValue(origin);
                try
                {
                    return new AsReachedValue<TNext>(
                        await craft.Yield(reached.Value()),
                        reached.Reversal()
                    );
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
