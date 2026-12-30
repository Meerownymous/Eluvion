using Tonga;
using Tonga.Optional;

namespace Eluvion.Seed;

/// <summary>Single case that has an outcome if its condition holds, and nothing if it doesn't.</summary>
/// <remarks>
/// Name your own case after the situation it answers, such as <c>UnknownTimeline</c>, and pass this one to its <see
/// cref="SeedEnvelope{T}"/>.
/// </remarks>
public sealed class ConditionalSeed<TOut>(Func<Task<bool>> holds, ISeed<TOut> outcome)
    : SeedEnvelope<IOptional<TOut>>(async () =>
    {
        IOptional<TOut> answered = new OptEmpty<TOut>();
        if (await holds())
            answered = new OptFull<TOut>(await outcome.Yield());
        return answered;
    })
{
    /// <summary>The given outcome, if the async condition holds.</summary>
    public ConditionalSeed(Func<Task<bool>> holds, TOut outcome) : this(holds, new AsSeed<TOut>(outcome))
    { }

    /// <summary>The given outcome, if the condition holds.</summary>
    public ConditionalSeed(Func<bool> holds, TOut outcome) : this(() => Task.FromResult(holds()), outcome)
    { }
}
