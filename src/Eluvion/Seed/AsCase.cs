using Tonga;
using Tonga.Optional;

namespace Eluvion.Seed;

/// <summary>A case on its own: the outcome where its condition holds, and nothing where it does not.</summary>
/// <remarks>
/// The condition is a question about the world the case was built with — the wish, the memory — and may
/// take its time, such as whether a store holds an id. The outcome is yielded only where it holds. Name a
/// case of your own after the situation it answers — <c>UnknownTimeline</c>, <c>UntitledTimeline</c> —
/// let it wear <see cref="CaseEnvelope{TOut}"/>, and verify a chain against it with <c>.VerifiedAgainst(…)</c>.
/// </remarks>
public sealed class AsCase<TOut>(Func<Task<bool>> holds, ISeed<TOut> outcome)
    : SeedEnvelope<IOptional<TOut>>(async () =>
    {
        if (await holds())
            return new OptFull<TOut>(await outcome.Yield());
        return new OptEmpty<TOut>();
    })
{
    /// <summary>The given outcome where the question holds.</summary>
    public AsCase(Func<Task<bool>> holds, TOut outcome) : this(
        holds,
        new AsSeed<TOut>(outcome)
    )
    { }

    /// <summary>The given outcome where the condition holds.</summary>
    public AsCase(Func<bool> holds, TOut outcome) : this(() => Task.FromResult(holds()), outcome)
    { }
}
