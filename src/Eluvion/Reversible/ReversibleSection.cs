using Eluvion.Trigger;

namespace Eluvion.Reversible;

/// <summary>A section under construction, running the steps gathered so far.</summary>
public sealed class ReversibleSection<TOrigin, T>(
    IEffect<ReversalFailure<TOrigin>> failureEffect,
    Func<TOrigin, Task<Noted<T>>> forward
) : IReversible<TOrigin, T>
{
    public IReversible<TOrigin, T> Effect(IEffect<T> fire) => Effect(fire, new Kept<T>());

    public IReversible<TOrigin, T> Effect(IEffect<T> fire, IEffect<T> reversal) =>
        new ReversibleSection<TOrigin, T>(
            failureEffect,
            async origin =>
            {
                var noted = await forward(origin);
                var taken = new TriggerLink(
                    new Taken<TOrigin, T>(failureEffect, origin, reversal, noted.Value),
                    noted.Reversal
                );
                try
                {
                    await fire.Act(noted.Value);
                }
                catch
                {
                    await taken.Fire();
                    throw;
                }
                return new Noted<T>(noted.Value, taken);
            }
        );

    public IReversible<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new ReversibleSection<TOrigin, TNext>(
            failureEffect,
            async origin =>
            {
                var noted = await forward(origin);
                try
                {
                    return new Noted<TNext>(
                        await craft.Yield(noted.Value),
                        noted.Reversal
                    );
                }
                catch
                {
                    await noted.Reversal.Fire();
                    throw;
                }
            }
        );

    public ICraft<TOrigin, T> Settled() => new Settled<TOrigin, T>(forward);
}
