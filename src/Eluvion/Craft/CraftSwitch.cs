using Tonga;

namespace Eluvion.Craft;

/// <summary>
/// Craft that yields the answer of the first case that has one for the value, or the result of another craft if none does.
/// </summary>
/// <remarks>
/// <see cref="Seed.SeedSwitch{TSeed}"/> picks an origin by conditions that don't know the value, while this one picks by the
/// value itself.
/// </remarks>
public sealed class CraftSwitch<TIn, TOut>(
    IEnumerable<ICraft<TIn, IOptional<TOut>>> cases,
    ICraft<TIn, TOut> otherwise
) : CraftEnvelope<TIn, TOut>((value, cancel) => Picked(cases, otherwise, value, cancel))
{
    private static async Task<TOut> Picked(
        IEnumerable<ICraft<TIn, IOptional<TOut>>> cases, ICraft<TIn, TOut> otherwise, TIn value, CancellationToken cancel
    )
    {
        var picked = otherwise;
        foreach (var cse in cases)
        {
            cancel.ThrowIfCancellationRequested();
            var answered = await cse.Yield(value, cancel);
            if (answered.Has())
            {
                picked = new AsCraft<TIn, TOut>(_ => answered.Value());
                break;
            }
        }
        cancel.ThrowIfCancellationRequested();
        return await picked.Yield(value, cancel);
    }
}

public static partial class CraftSmarts
{
    /// <summary>
    /// This craft, with its output transformed by the first case that has an answer for it, or by another craft if none
    /// does.
    /// </summary>
    public static ICraft<TInput, TCraftedFurther> Switch<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin,
        IEnumerable<ICraft<TCrafted, IOptional<TCraftedFurther>>> cases,
        ICraft<TCrafted, TCraftedFurther> otherwise
    ) =>
        origin.Craft(new CraftSwitch<TCrafted, TCraftedFurther>(cases, otherwise));
}
