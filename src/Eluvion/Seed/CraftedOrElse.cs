using Eluvion.Craft;
using OneOf;

namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 1 of the 2 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1>, OneOf<T, T1>> CraftOrElse<T, TFailed, T1>(
        this ISection<T, OneOf<T, T1>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T1 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1>>(made =>
                    made.Match(
                        OneOf<T, T1>.FromT0,
                        _ => OneOf<T, T1>.FromT1(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 1 of the 3 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2>, OneOf<T, T1, T2>> CraftOrElse<T, TFailed, T1, T2>(
        this ISection<T, OneOf<T, T1, T2>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T1 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2>>(made =>
                    made.Match(
                        OneOf<T, T1, T2>.FromT0,
                        _ => OneOf<T, T1, T2>.FromT1(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 2 of the 3 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2>, OneOf<T, T1, T2>> CraftOrElse<T, TFailed, T1, T2>(
        this ISection<T, OneOf<T, T1, T2>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T2 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2>>(made =>
                    made.Match(
                        OneOf<T, T1, T2>.FromT0,
                        _ => OneOf<T, T1, T2>.FromT2(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 1 of the 4 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3>, OneOf<T, T1, T2, T3>> CraftOrElse<T, TFailed, T1, T2, T3>(
        this ISection<T, OneOf<T, T1, T2, T3>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T1 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3>.FromT0,
                        _ => OneOf<T, T1, T2, T3>.FromT1(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 2 of the 4 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3>, OneOf<T, T1, T2, T3>> CraftOrElse<T, TFailed, T1, T2, T3>(
        this ISection<T, OneOf<T, T1, T2, T3>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T2 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3>.FromT0,
                        _ => OneOf<T, T1, T2, T3>.FromT2(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 3 of the 4 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3>, OneOf<T, T1, T2, T3>> CraftOrElse<T, TFailed, T1, T2, T3>(
        this ISection<T, OneOf<T, T1, T2, T3>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T3 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3>.FromT0,
                        _ => OneOf<T, T1, T2, T3>.FromT3(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 1 of the 5 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4>, OneOf<T, T1, T2, T3, T4>> CraftOrElse<T, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<T, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T1 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4>.FromT1(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 2 of the 5 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4>, OneOf<T, T1, T2, T3, T4>> CraftOrElse<T, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<T, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T2 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4>.FromT2(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 3 of the 5 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4>, OneOf<T, T1, T2, T3, T4>> CraftOrElse<T, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<T, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T3 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4>.FromT3(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 4 of the 5 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4>, OneOf<T, T1, T2, T3, T4>> CraftOrElse<T, TFailed, T1, T2, T3, T4>(
        this ISection<T, OneOf<T, T1, T2, T3, T4>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T4 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4>.FromT4(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 1 of the 6 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5>, OneOf<T, T1, T2, T3, T4, T5>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T1 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5>.FromT1(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 2 of the 6 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5>, OneOf<T, T1, T2, T3, T4, T5>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T2 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5>.FromT2(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 3 of the 6 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5>, OneOf<T, T1, T2, T3, T4, T5>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T3 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5>.FromT3(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 4 of the 6 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5>, OneOf<T, T1, T2, T3, T4, T5>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T4 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5>.FromT4(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 5 of the 6 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5>, OneOf<T, T1, T2, T3, T4, T5>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T5 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5>.FromT5(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 1 of the 7 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T1 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6>.FromT1(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 2 of the 7 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T2 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6>.FromT2(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 3 of the 7 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T3 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6>.FromT3(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 4 of the 7 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T4 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6>.FromT4(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 5 of the 7 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T5 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6>.FromT5(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 6 of the 7 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6>, OneOf<T, T1, T2, T3, T4, T5, T6>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T6 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6>.FromT6(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 1 of the 8 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T1 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT1(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 2 of the 8 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T2 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT2(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 3 of the 8 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T3 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT3(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 4 of the 8 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T4 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT4(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 5 of the 8 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T5 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT5(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 6 of the 8 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T6 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT6(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 7 of the 8 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T7 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7>.FromT7(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 1 of the 9 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T1 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT1(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 2 of the 9 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T2 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT2(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 3 of the 9 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T3 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT3(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 4 of the 9 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T4 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT4(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 5 of the 9 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T5 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT5(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 6 of the 9 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T6 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT6(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 7 of the 9 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T7 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT7(otherwise)
                    )
                )
            );

    /// <summary>
    /// This section with its value transformed by the given craft: what the craft makes where it makes the value,
    /// and the given answer, case 8 of the 9 cases of the outcome, where it makes the other case.
    /// </summary>
    public static ISection<OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> CraftOrElse<T, TFailed, T1, T2, T3, T4, T5, T6, T7, T8>(
        this ISection<T, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        ICraft<T, OneOf<T, TFailed>> craft,
        T8 otherwise
    ) =>
        section.Craft(craft)
            .Craft(
                new AsCraft<OneOf<T, TFailed>, OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>>(made =>
                    made.Match(
                        OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT0,
                        _ => OneOf<T, T1, T2, T3, T4, T5, T6, T7, T8>.FromT8(otherwise)
                    )
                )
            );
}
