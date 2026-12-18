using Tonga;

namespace Eluvion.Craft;

/// <summary>
/// A craft that yields through the first of its cases that answers for the value it is given, and
/// through the craft it is told to take otherwise where none does.
/// </summary>
/// <remarks>
/// Where <see cref="Seed.SeedSwitch{TSeed}"/> picks an origin by conditions that know nothing of a value,
/// this one picks by the value itself, so a decision that rests on what a chain has read so far stays a
/// step of the chain. A case is an <see cref="AsCase{TIn,TOut}"/> or a class wearing
/// <see cref="CaseEnvelope{TIn,TOut}"/>; the cases are asked in their order, at every yield, and the
/// first one that answers ends the asking. Taking otherwise is a parameter rather than a case, so no
/// switch can quietly lack it.
/// </remarks>
public sealed class CraftSwitch<TIn, TOut>(
    IEnumerable<ICraft<TIn, IOptional<TOut>>> cases,
    ICraft<TIn, TOut> otherwise
) : CraftEnvelope<TIn, TOut>(ipt => Picked(cases, otherwise, ipt))
{
    private static async Task<TOut> Picked(
        IEnumerable<ICraft<TIn, IOptional<TOut>>> cases, ICraft<TIn, TOut> otherwise, TIn ipt
    )
    {
        foreach (var cse in cases)
        {
            var answered = await cse.Yield(ipt);
            if (answered.Has())
                return answered.Value();
        }
        return await otherwise.Yield(ipt);
    }
}

public static partial class CraftSmarts
{
    /// <summary>
    /// This craft with its output crafted further through the first of the cases that answers for it,
    /// and through the given craft where none does. The cases are asked at every yield.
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
