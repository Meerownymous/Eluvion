using Eluvion.Craft;
using Eluvion.Opening;
using OneOf;

namespace Eluvion.Seed;

/// <summary>Craft to open on a section, with an answer made from its input and its other case if it returns that case.</summary>
public sealed class CraftOrElseOpening<T, TCrafted, TFailed, TAnswer, TOutcome>(
    ICraft<T, OneOf<TCrafted, TFailed>> craft,
    Func<TCrafted, TOutcome> craftedAsOutcome,
    Func<T, TFailed, TAnswer> failedAsAnswer,
    Func<TAnswer, TOutcome> answerAsOutcome
) : OpeningEnvelope<ISection<T, TOutcome>, ISection<TOutcome, TOutcome>>((origin, extending) =>
    origin.Craft(
        Answered(
            extending.Extended(craft),
            craftedAsOutcome,
            (value, failed) =>
                answerAsOutcome(failedAsAnswer(value, failed))
        )
    )
)
{
    private static AsCraft<T, TOutcome> Answered(
        ICraft<T, OneOf<TCrafted, TFailed>> extended, Func<TCrafted, TOutcome> craftedAsOutcome, Func<T, TFailed, TOutcome> failedAsOutcome
    ) =>
        new(async (value, cancel) =>
            (await extended.Yield(value, cancel))
                .Match(
                    craftedAsOutcome,
                    failed => failedAsOutcome(value, failed)
                )
        );
}

public static partial class SeedSmarts
{
    /// <summary>
    /// This section, with its value crafted, or case 1 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1>, OneOf<TCrafted, T1>> CraftOrElse<T, TCrafted, TFailed, T1>(
        this ISection<T, OneOf<TCrafted, T1>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T1> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T1, OneOf<TCrafted, T1>>(
                craft,
                OneOf<TCrafted, T1>.FromT0,
                answer,
                OneOf<TCrafted, T1>.FromT1
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 1 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2>, OneOf<TCrafted, T1, T2>> CraftOrElse<T, TCrafted, TFailed, T1, T2>(
        this ISection<T, OneOf<TCrafted, T1, T2>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T1> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T1, OneOf<TCrafted, T1, T2>>(
                craft,
                OneOf<TCrafted, T1, T2>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2>.FromT1
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 2 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2>, OneOf<TCrafted, T1, T2>> CraftOrElse<T, TCrafted, TFailed, T1, T2>(
        this ISection<T, OneOf<TCrafted, T1, T2>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T2> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T2, OneOf<TCrafted, T1, T2>>(
                craft,
                OneOf<TCrafted, T1, T2>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2>.FromT2
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 1 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3>, OneOf<TCrafted, T1, T2, T3>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T1> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T1, OneOf<TCrafted, T1, T2, T3>>(
                craft,
                OneOf<TCrafted, T1, T2, T3>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3>.FromT1
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 2 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3>, OneOf<TCrafted, T1, T2, T3>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T2> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T2, OneOf<TCrafted, T1, T2, T3>>(
                craft,
                OneOf<TCrafted, T1, T2, T3>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3>.FromT2
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 3 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3>, OneOf<TCrafted, T1, T2, T3>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T3> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T3, OneOf<TCrafted, T1, T2, T3>>(
                craft,
                OneOf<TCrafted, T1, T2, T3>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3>.FromT3
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 1 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T1> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T1, OneOf<TCrafted, T1, T2, T3, T4>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4>.FromT1
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 2 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T2> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T2, OneOf<TCrafted, T1, T2, T3, T4>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4>.FromT2
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 3 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T3> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T3, OneOf<TCrafted, T1, T2, T3, T4>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4>.FromT3
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 4 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T4> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T4, OneOf<TCrafted, T1, T2, T3, T4>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4>.FromT4
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 1 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T1> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T1, OneOf<TCrafted, T1, T2, T3, T4, T5>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT1
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 2 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T2> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T2, OneOf<TCrafted, T1, T2, T3, T4, T5>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT2
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 3 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T3> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T3, OneOf<TCrafted, T1, T2, T3, T4, T5>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT3
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 4 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T4> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T4, OneOf<TCrafted, T1, T2, T3, T4, T5>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT4
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 5 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T5> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T5, OneOf<TCrafted, T1, T2, T3, T4, T5>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT5
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 1 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T1> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T1, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT1
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 2 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T2> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T2, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT2
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 3 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T3> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T3, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT3
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 4 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T4> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T4, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT4
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 5 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T5> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T5, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT5
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 6 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T6> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T6, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT6
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 1 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T1> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T1, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT1
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 2 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T2> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T2, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT2
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 3 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T3> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T3, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT3
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 4 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T4> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T4, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT4
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 5 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T5> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T5, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT5
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 6 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T6> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T6, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT6
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 7 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T7> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T7, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT7
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 1 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T1> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T1, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT1
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 2 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T2> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T2, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT2
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 3 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T3> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T3, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT3
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 4 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T4> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T4, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT4
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 5 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T5> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T5, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT5
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 6 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T6> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T6, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT6
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 7 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T7> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T7, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT7
            )
        );

    /// <summary>
    /// This section, with its value crafted, or case 8 of its outcome made from that value and the other case of the craft.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<TCrafted, TFailed>> craft,
        Func<T, TFailed, T8> answer
    ) =>
        section.Opened(
            new CraftOrElseOpening<T, TCrafted, TFailed, T8, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                answer,
                OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT8
            )
        );
}
