using System.Runtime.CompilerServices;
using Tonga;
using Tonga.Optional;

namespace Eluvion.Seed;

/// <summary>Single case that has an outcome if its condition holds, and nothing if it doesn't.</summary>
/// <remarks>
/// Name your own case after the situation it answers, such as <c>UnknownTimeline</c>, and pass this one to its <see
/// cref="SeedEnvelope{T}"/>.
/// </remarks>
[method: OverloadResolutionPriority(1)]
public sealed class ConditionalSeed<TOut>(Func<CancellationToken, Task<bool>> holds, ISeed<TOut> outcome)
    : SeedEnvelope<IOptional<TOut>>(async cancel =>
    {
        IOptional<TOut> answered = new OptEmpty<TOut>();
        if (await holds(cancel))
        {
            cancel.ThrowIfCancellationRequested();
            answered = new OptFull<TOut>(
                await outcome.Yield(cancel)
            );
        }
        return answered;
    })
{
    /// <summary>The outcome of the seed, if the async condition holds.</summary>
    public ConditionalSeed(Func<Task<bool>> holds, ISeed<TOut> outcome) : this(_ => holds(), outcome)
    { }

    /// <summary>The given outcome, if the cancellable async condition holds.</summary>
    [OverloadResolutionPriority(1)]
    public ConditionalSeed(Func<CancellationToken, Task<bool>> holds, TOut outcome) : this(holds, new AsSeed<TOut>(outcome))
    { }

    /// <summary>The given outcome, if the async condition holds.</summary>
    public ConditionalSeed(Func<Task<bool>> holds, TOut outcome) : this(holds, new AsSeed<TOut>(outcome))
    { }

    /// <summary>The given outcome, if the condition holds.</summary>
    public ConditionalSeed(Func<bool> holds, TOut outcome) : this(() => Task.FromResult(holds()), outcome)
    { }
}
