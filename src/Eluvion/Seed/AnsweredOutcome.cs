using Eluvion.Craft;
using OneOf;

namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>This seed, with its outcome answered by one function for each of the 2 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, TAnswer>(
        this ISeed<OneOf<T0, T1>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer
    ) =>
        origin.Craft(new Answered<T0, T1, TAnswer>(case0AsAnswer, case1AsAnswer));

    /// <summary>This section, finished, with its outcome answered by one function for each of the 2 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, TAnswer>(
        this ISection<OneOf<T0, T1>, OneOf<T0, T1>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer
    ) =>
        section.Opened(
            new AnsweredOpening<OneOf<T0, T1>, TAnswer>(
                new Answered<T0, T1, TAnswer>(case0AsAnswer, case1AsAnswer)
            )
        );

    /// <summary>This seed, with its outcome answered by one function for each of the 3 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, TAnswer>(
        this ISeed<OneOf<T0, T1, T2>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer
    ) =>
        origin.Craft(new Answered<T0, T1, T2, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer));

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

    /// <summary>This seed, with its outcome answered by one function for each of the 4 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer
    ) =>
        origin.Craft(new Answered<T0, T1, T2, T3, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer));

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

    /// <summary>This seed, with its outcome answered by one function for each of the 5 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer
    ) =>
        origin.Craft(new Answered<T0, T1, T2, T3, T4, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer));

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

    /// <summary>This seed, with its outcome answered by one function for each of the 6 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer
    ) =>
        origin.Craft(new Answered<T0, T1, T2, T3, T4, T5, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer));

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

    /// <summary>This seed, with its outcome answered by one function for each of the 7 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer
    ) =>
        origin.Craft(new Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer));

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

    /// <summary>This seed, with its outcome answered by one function for each of the 8 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer,
        Func<T7, TAnswer> case7AsAnswer
    ) =>
        origin.Craft(new Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer));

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

    /// <summary>This seed, with its outcome answered by one function for each of the 9 cases.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>> origin,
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
        origin.Craft(new Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer, case8AsAnswer));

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

    // This is the one place where a smart runs what it wraps, so ELV14_SmartRun and SNIP1025_InstantiatingSmart are off only here.
    // .Yield with an answer for each case is short for .Answered(...).Yield(), for the edge that turns an outcome into its
    // reply. ADR 0002, docs/adr/0002-the-rules-ship-as-their-own-package.md, records why.
#pragma warning disable ELV14_SmartRun, SNIP1025_InstantiatingSmart

    /// <summary>Answer to the outcome of this seed, from one function for each of the 2 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, TAnswer>(
        this ISeed<OneOf<T0, T1>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        CancellationToken cancel = default
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this section, from one function for each of the 2 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, TAnswer>(
        this ISection<OneOf<T0, T1>, OneOf<T0, T1>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        CancellationToken cancel = default
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this seed, from one function for each of the 3 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, TAnswer>(
        this ISeed<OneOf<T0, T1, T2>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        CancellationToken cancel = default
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this section, from one function for each of the 3 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, TAnswer>(
        this ISection<OneOf<T0, T1, T2>, OneOf<T0, T1, T2>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        CancellationToken cancel = default
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this seed, from one function for each of the 4 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        CancellationToken cancel = default
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this section, from one function for each of the 4 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3>, OneOf<T0, T1, T2, T3>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        CancellationToken cancel = default
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this seed, from one function for each of the 5 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        CancellationToken cancel = default
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this section, from one function for each of the 5 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4>, OneOf<T0, T1, T2, T3, T4>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        CancellationToken cancel = default
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this seed, from one function for each of the 6 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        CancellationToken cancel = default
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this section, from one function for each of the 6 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5>, OneOf<T0, T1, T2, T3, T4, T5>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        CancellationToken cancel = default
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this seed, from one function for each of the 7 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer,
        CancellationToken cancel = default
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this section, from one function for each of the 7 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6>, OneOf<T0, T1, T2, T3, T4, T5, T6>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer,
        CancellationToken cancel = default
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this seed, from one function for each of the 8 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer,
        Func<T7, TAnswer> case7AsAnswer,
        CancellationToken cancel = default
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this section, from one function for each of the 8 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>, OneOf<T0, T1, T2, T3, T4, T5, T6, T7>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer,
        Func<T7, TAnswer> case7AsAnswer,
        CancellationToken cancel = default
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this seed, from one function for each of the 9 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer,
        Func<T7, TAnswer> case7AsAnswer,
        Func<T8, TAnswer> case8AsAnswer,
        CancellationToken cancel = default
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer, case8AsAnswer)
            .Yield(cancel);

    /// <summary>Answer to the outcome of this section, from one function for each of the 9 cases.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer,
        Func<T7, TAnswer> case7AsAnswer,
        Func<T8, TAnswer> case8AsAnswer,
        CancellationToken cancel = default
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer, case8AsAnswer)
            .Yield(cancel);
#pragma warning restore ELV14_SmartRun, SNIP1025_InstantiatingSmart
}
