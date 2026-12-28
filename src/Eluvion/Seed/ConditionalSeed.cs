using Tonga;
using Tonga.Optional;

namespace Eluvion.Seed;

/// <summary>A case on its own: the outcome where its condition holds, and nothing where it does not.</summary>
/// <remarks>
/// Name a case of your own after the situation it answers, such as <c>UnknownTimeline</c>, and let its
/// <see cref="SeedEnvelope{T}"/> hold this one.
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
    /// <summary>The given outcome where the question holds.</summary>
    public ConditionalSeed(Func<Task<bool>> holds, TOut outcome) : this(holds, new AsSeed<TOut>(outcome))
    { }

    /// <summary>The given outcome where the condition holds.</summary>
    public ConditionalSeed(Func<bool> holds, TOut outcome) : this(() => Task.FromResult(holds()), outcome)
    { }
}
