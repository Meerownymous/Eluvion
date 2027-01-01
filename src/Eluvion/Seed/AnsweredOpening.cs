using Eluvion.Craft;
using OneOf;
using Eluvion.Opening;

namespace Eluvion.Seed;

/// <summary>Seed to open on a section, with the answer to that section's outcome.</summary>
public sealed class AnsweredOpening<TOutcome, TAnswer>(ICraft<TOutcome, TAnswer> answer)
    : OpeningEnvelope<ISection<TOutcome, TOutcome>, ISeed<TAnswer>>((origin, _) =>
        origin.Settled()
            .Craft(answer)
    );

public static partial class SeedSmarts
{
    /// <summary>This section, finished, with its outcome answered by one function for each of the 2 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, TAnswer>(
        this ISection<OneOf<T0, T1>, OneOf<T0, T1>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer
    ) =>
        section.Opened(
            new AnsweredOpening<OneOf<T0, T1>, TAnswer>(new Answered<T0, T1, TAnswer>(case0AsAnswer, case1AsAnswer))
        );

    /// <summary>This section, finished, with its outcome answered by one function for each of the 3 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, TAnswer>(
        this ISection<OneOf<T0, T1, T2>, OneOf<T0, T1, T2>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer
    ) =>
        section.Opened(
            new AnsweredOpening<OneOf<T0, T1, T2>, TAnswer>(
                new Answered<T0, T1, T2, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer)
            )
        );

    /// <summary>This section, finished, with its outcome answered by one function for each of the 4 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3>, OneOf<T0, T1, T2, T3>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer
    ) =>
        section.Opened(
            new AnsweredOpening<OneOf<T0, T1, T2, T3>, TAnswer>(
                new Answered<T0, T1, T2, T3, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer)
            )
        );

    /// <summary>This section, finished, with its outcome answered by one function for each of the 5 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4>, OneOf<T0, T1, T2, T3, T4>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer
    ) =>
        section.Opened(
            new AnsweredOpening<OneOf<T0, T1, T2, T3, T4>, TAnswer>(
                new Answered<T0, T1, T2, T3, T4, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer)
            )
        );

    /// <summary>This section, finished, with its outcome answered by one function for each of the 6 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5>, OneOf<T0, T1, T2, T3, T4, T5>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer
    ) =>
        section.Opened(
            new AnsweredOpening<OneOf<T0, T1, T2, T3, T4, T5>, TAnswer>(
                new Answered<T0, T1, T2, T3, T4, T5, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer)
            )
        );

    /// <summary>This section, finished, with its outcome answered by one function for each of the 7 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6>, OneOf<T0, T1, T2, T3, T4, T5, T6>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer
    ) =>
        section.Opened(
            new AnsweredOpening<OneOf<T0, T1, T2, T3, T4, T5, T6>, TAnswer>(
                new Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer)
            )
        );

    /// <summary>This section, finished, with its outcome answered by one function for each of the 8 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>, OneOf<T0, T1, T2, T3, T4, T5, T6, T7>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer,
        Func<T7, TAnswer> case7AsAnswer
    ) =>
        section.Opened(
            new AnsweredOpening<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>, TAnswer>(
                new Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer)
            )
        );

    /// <summary>This section, finished, with its outcome answered by one function for each of the 9 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer,
        Func<T7, TAnswer> case7AsAnswer,
        Func<T8, TAnswer> case8AsAnswer
    ) =>
        section.Opened(
            new AnsweredOpening<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>, TAnswer>(
                new Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer, case8AsAnswer)
            )
        );
}
