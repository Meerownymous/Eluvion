using Tonga;

namespace Eluvion.Craft;

/// <summary>
/// A craft that yields through the first of its cases that answers for the value, and through another craft where
/// none does.
/// </summary>
/// <remarks>
/// Where <see cref="Seed.SeedSwitch{TSeed}"/> picks an origin by conditions that know nothing of a value, this one picks
/// by the value itself.
/// </remarks>
public sealed class CraftSwitch<TIn, TOut>(
    IEnumerable<ICraft<TIn, IOptional<TOut>>> cases,
    ICraft<TIn, TOut> otherwise
) : CraftEnvelope<TIn, TOut>(value => Picked(cases, otherwise, value))
{
    private static async Task<TOut> Picked(
        IEnumerable<ICraft<TIn, IOptional<TOut>>> cases, ICraft<TIn, TOut> otherwise, TIn value
    )
    {
        var picked = otherwise;
        foreach (var cse in cases)
        {
            var answered = await cse.Yield(value);
            if (answered.Has())
            {
                picked = new AsCraft<TIn, TOut>(_ => answered.Value());
                break;
            }
        }
        return await picked.Yield(value);
    }
}

public static partial class CraftSmarts
{
    /// <summary>
    /// This craft with its output crafted further by the first case that answers for it, and by another craft where none does.
    /// </summary>
    public static ICraft<TInput, TCraftedFurther> Switch<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin,
        IEnumerable<ICraft<TCrafted, IOptional<TCraftedFurther>>> cases,
        ICraft<TCrafted, TCraftedFurther> otherwise
    ) =>
        origin.Craft(
            new CraftSwitch<TCrafted, TCraftedFurther>(cases, otherwise)
        );
}
