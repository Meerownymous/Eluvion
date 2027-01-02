using OneOf;
using Tonga.Enumerable;

namespace Eluvion.Seed;

/// <summary>Attempts of a chain, up to the given number, each followed by another one if its outcome is a refused case.</summary>
public sealed class RetriedOn<TOutcome>(ISeed<TOutcome> chain, IFact<Type> refused, int attempts) : EnumerableEnvelope<ISeed<Attempt<TOutcome>>>(
    Enumerable.Range(
        1,
        Math.Max(1, attempts)
    ).Select(number =>
        new AsSeed<Attempt<TOutcome>>(async cancel =>
        {
            var cases = typeof(TOutcome).GetGenericArguments();
            if (!cases.Any(refused.Holds))
                throw new ArgumentException(
                    $"RetriedOn waits for {refused.Description()}, but the outcome is only {string.Join(" or ", cases.Select(one => one.Name))}."
                );
            var outcome = await chain.Yield(cancel);
            return new Attempt<TOutcome>(
                outcome,
                number < attempts && refused.Holds(cases[outcome.Index])
            );
        })
    )
) where TOutcome : IOneOf
{
    /// <summary>Attempts of a chain that ends in a section, up to the given number.</summary>
    public RetriedOn(ISection<TOutcome, TOutcome> section, IFact<Type> refused, int attempts) : this(
        section.Settled(),
        refused,
        attempts
    )
    { }
}

/// <summary>Attempt of a use case, with its outcome and whether another attempt follows.</summary>
public sealed record Attempt<TOutcome>(TOutcome Outcome, bool IsFollowed);

public static partial class SeedSmarts
{
    /// <summary>Attempts of a use case with this chain, up to the given number, as long as the outcome is a refused case.</summary>
    public static IEnumerable<ISeed<Attempt<TOutcome>>> RetriedOn<TOutcome>(
        this ISeed<TOutcome> chain, IFact<Type> refused, int attempts
    ) where TOutcome : IOneOf =>
        new RetriedOn<TOutcome>(chain, refused, attempts);

    /// <summary>Attempts of a use case with this section, up to the given number, as long as the outcome is a refused case.</summary>
    public static IEnumerable<ISeed<Attempt<TOutcome>>> RetriedOn<TOutcome>(
        this ISection<TOutcome, TOutcome> section, IFact<Type> refused, int attempts
    ) where TOutcome : IOneOf =>
        new RetriedOn<TOutcome>(section, refused, attempts);
}
