using Eluvion.Craft;
using OneOf;

namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 1 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1>, OneOf<T, T1>> CraftOrElse<T, TFailed, T1>(
        this ISection<T, OneOf<T, T1>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T1> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1>>(
                craft,
                OneOf<T, T1>.FromT0,
                value =>
                    OneOf<T, T1>.FromT1(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 1 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2>, OneOf<T, T1, T2>> CraftOrElse<T, TFailed, T1, T2>(
        this ISection<T, OneOf<T, T1, T2>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T1> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2>>(
                craft,
                OneOf<T, T1, T2>.FromT0,
                value =>
                    OneOf<T, T1, T2>.FromT1(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 2 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2>, OneOf<T, T1, T2>> CraftOrElse<T, TFailed, T1, T2>(
        this ISection<T, OneOf<T, T1, T2>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T2> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2>>(
                craft,
                OneOf<T, T1, T2>.FromT0,
                value =>
                    OneOf<T, T1, T2>.FromT2(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 1 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3>, OneOf<T, T1, T2, T3>> CraftOrElse<T, TFailed, T1, T2, T3>(
        this ISection<T, OneOf<T, T1, T2, T3>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T1> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3>>(
                craft,
                OneOf<T, T1, T2, T3>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3>.FromT1(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 2 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3>, OneOf<T, T1, T2, T3>> CraftOrElse<T, TFailed, T1, T2, T3>(
        this ISection<T, OneOf<T, T1, T2, T3>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T2> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3>>(
                craft,
                OneOf<T, T1, T2, T3>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3>.FromT2(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 3 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3>, OneOf<T, T1, T2, T3>> CraftOrElse<T, TFailed, T1, T2, T3>(
        this ISection<T, OneOf<T, T1, T2, T3>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T3> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3>>(
                craft,
                OneOf<T, T1, T2, T3>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3>.FromT3(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 1 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4>, OneOf<T, T1, T2, T3, T4>> CraftOrElse<T, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<T, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T1> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4>>(
                craft,
                OneOf<T, T1, T2, T3, T4>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4>.FromT1(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 2 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4>, OneOf<T, T1, T2, T3, T4>> CraftOrElse<T, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<T, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T2> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4>>(
                craft,
                OneOf<T, T1, T2, T3, T4>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4>.FromT2(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 3 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4>, OneOf<T, T1, T2, T3, T4>> CraftOrElse<T, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<T, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T3> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4>>(
                craft,
                OneOf<T, T1, T2, T3, T4>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4>.FromT3(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 4 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4>, OneOf<T, T1, T2, T3, T4>> CraftOrElse<T, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<T, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T4> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4>>(
                craft,
                OneOf<T, T1, T2, T3, T4>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4>.FromT4(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 1 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5>, OneOf<T, T1, T2, T3, T4, T5>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T1> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5>.FromT1(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 2 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5>, OneOf<T, T1, T2, T3, T4, T5>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T2> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5>.FromT2(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 3 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5>, OneOf<T, T1, T2, T3, T4, T5>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T3> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5>.FromT3(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 4 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5>, OneOf<T, T1, T2, T3, T4, T5>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T4> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5>.FromT4(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 5 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5>, OneOf<T, T1, T2, T3, T4, T5>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T5> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5>.FromT5(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 1 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T1> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6>.FromT1(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 2 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T2> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6>.FromT2(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 3 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T3> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6>.FromT3(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 4 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T4> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6>.FromT4(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 5 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T5> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6>.FromT5(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 6 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T6> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6>.FromT6(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 1 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T1> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT1(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 2 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T2> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT2(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 3 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T3> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT3(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 4 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T4> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT4(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 5 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T5> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT5(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 6 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T6> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT6(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 7 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T7> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT7(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 1 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T1> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT1(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 2 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T2> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT2(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 3 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T3> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT3(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 4 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T4> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT4(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 5 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T5> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT5(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 6 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T6> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT6(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 7 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T7> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT7(
                        answer(value)
                    )
            )
        );

    /// <summary>
    /// This section with its value crafted further, or answered from that value as case 8 of its outcome where the
    /// craft makes its other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        Func<T, T8> answer
    ) =>
        section.Opened(
            new CraftedOrElseOpening<T, TFailed, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(
                craft,
                OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                value =>
                    OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT8(
                        answer(value)
                    )
            )
        );

    /// <summary>This seed with its value crafted, or with a case made from the exception where the craft throws it.</summary>
    public static ISeed<OneOf<TCrafted, TCase>> CraftOrElse<T, TCrafted, TException, TCase>(
        this ISeed<T> origin,
        ICraft<T, TCrafted> craft,
        Func<TException, TCase> failureAsCase
    ) where TException : Exception =>
        origin.Opened(
            new SeedCraftOpening<T, OneOf<TCrafted, TCase>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, TCase>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, TCase>.FromT0,
                    failure =>
                        OneOf<TCrafted, TCase>.FromT1(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 1 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1>, OneOf<TCrafted, T1>> CraftOrElse<T, TCrafted, TException, T1>(
        this ISection<T, OneOf<TCrafted, T1>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T1> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1>, OneOf<TCrafted, T1>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1>.FromT1(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 1 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2>, OneOf<TCrafted, T1, T2>> CraftOrElse<T, TCrafted, TException, T1, T2>(
        this ISection<T, OneOf<TCrafted, T1, T2>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T1> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2>, OneOf<TCrafted, T1, T2>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2>.FromT1(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 2 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2>, OneOf<TCrafted, T1, T2>> CraftOrElse<T, TCrafted, TException, T1, T2>(
        this ISection<T, OneOf<TCrafted, T1, T2>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T2> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2>, OneOf<TCrafted, T1, T2>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2>.FromT2(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 1 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3>, OneOf<TCrafted, T1, T2, T3>> CraftOrElse<T, TCrafted, TException, T1, T2, T3>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T1> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3>, OneOf<TCrafted, T1, T2, T3>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3>.FromT1(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 2 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3>, OneOf<TCrafted, T1, T2, T3>> CraftOrElse<T, TCrafted, TException, T1, T2, T3>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T2> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3>, OneOf<TCrafted, T1, T2, T3>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3>.FromT2(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 3 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3>, OneOf<TCrafted, T1, T2, T3>> CraftOrElse<T, TCrafted, TException, T1, T2, T3>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T3> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3>, OneOf<TCrafted, T1, T2, T3>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3>.FromT3(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 1 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T1> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4>.FromT1(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 2 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T2> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4>.FromT2(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 3 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T3> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4>.FromT3(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 4 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T4> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4>, OneOf<TCrafted, T1, T2, T3, T4>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4>.FromT4(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 1 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T1> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT1(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 2 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T2> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT2(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 3 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T3> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT3(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 4 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T4> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT4(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 5 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T5> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5>, OneOf<TCrafted, T1, T2, T3, T4, T5>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5>.FromT5(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 1 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T1> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT1(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 2 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T2> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT2(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 3 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T3> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT3(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 4 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T4> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT4(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 5 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T5> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT5(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 6 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T6> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6>.FromT6(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 1 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T1> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT1(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 2 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T2> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT2(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 3 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T3> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT3(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 4 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T4> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT4(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 5 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T5> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT5(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 6 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T6> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT6(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 7 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T7> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7>.FromT7(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 1 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T1> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT1(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 2 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T2> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT2(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 3 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T3> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT3(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 4 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T4> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT4(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 5 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T5> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT5(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 6 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T6> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT6(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 7 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T7> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT7(
                            failureAsCase(failure)
                        )
                )
            )
        );

    /// <summary>
    /// This section with its value crafted, or with case 8 of its outcome made from the exception where the craft throws it.
    /// </summary>
    public static ISection<OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TCrafted, TException, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, TCrafted> craft,
        Func<TException, T8> failureAsCase
    ) where TException : Exception =>
        section.Opened(
            new SectionCraftOpening<T, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(extending =>
                new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>>(
                    extending.Extended(craft),
                    OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                    failure =>
                        OneOf<TCrafted, T1, T2, T3, T4, T5, T6, T7, T8>.FromT8(
                            failureAsCase(failure)
                        )
                )
            )
        );
}
