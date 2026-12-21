using Eluvion.Effect;

namespace Eluvion.Reversible;

/// <summary>Extension methods that open a reversible section on a seed or a section, or give one a trigger.</summary>
public static partial class ReversibleSmarts
{
    /// <summary>This section with the given trigger as its next step, which has nothing to take back.</summary>
    public static IReversible<TOrigin, T> Trigger<TOrigin, T>(
        this IReversible<TOrigin, T> origin, ITrigger trigger
    ) =>
        origin.Effect(
            new AsEffect<T>(trigger)
        );

    /// <summary>This section with the given trigger as its next step, which has nothing to take back.</summary>
    public static IReversibleSeed<TOrigin, T> Trigger<TOrigin, T>(
        this IReversibleSeed<TOrigin, T> origin, ITrigger trigger
    ) =>
        origin.Effect(
            new AsEffect<T>(trigger)
        );

    /// <summary>This section with the given trigger as its next step, which has nothing to take back.</summary>
    public static IReversibleSection<TOrigin, T, TOutcome> Trigger<TOrigin, T, TOutcome>(
        this IReversibleSection<TOrigin, T, TOutcome> origin, ITrigger trigger
    ) =>
        origin.Effect(
            new AsEffect<T>(trigger)
        );
}
