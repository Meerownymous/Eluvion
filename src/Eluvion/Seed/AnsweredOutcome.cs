using Eluvion.Craft;
using OneOf;

namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>This seed with its outcome of 2 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, TAnswer>(
        this ISeed<OneOf<T0, T1>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer
    ) =>
        new AnsweredSeed<OneOf<T0, T1>, TAnswer>(
            origin,
            new Answered<T0, T1, TAnswer>(case0AsAnswer, case1AsAnswer)
        );

    /// <summary>This section settled, its outcome of 2 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, TAnswer>(
        this ISection<OneOf<T0, T1>, OneOf<T0, T1>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer
    ) =>
        new AnsweredSeed<OneOf<T0, T1>, TAnswer>(
            section,
            new Answered<T0, T1, TAnswer>(case0AsAnswer, case1AsAnswer)
        );

    /// <summary>This seed with its outcome of 3 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, TAnswer>(
        this ISeed<OneOf<T0, T1, T2>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer
    ) =>
        new AnsweredSeed<OneOf<T0, T1, T2>, TAnswer>(
            origin,
            new Answered<T0, T1, T2, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer)
        );

    /// <summary>This section settled, its outcome of 3 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, TAnswer>(
        this ISection<OneOf<T0, T1, T2>, OneOf<T0, T1, T2>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer
    ) =>
        new AnsweredSeed<OneOf<T0, T1, T2>, TAnswer>(
            section,
            new Answered<T0, T1, T2, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer)
        );

    /// <summary>This seed with its outcome of 4 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer
    ) =>
        new AnsweredSeed<OneOf<T0, T1, T2, T3>, TAnswer>(
            origin,
            new Answered<T0, T1, T2, T3, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer)
        );

    /// <summary>This section settled, its outcome of 4 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3>, OneOf<T0, T1, T2, T3>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer
    ) =>
        new AnsweredSeed<OneOf<T0, T1, T2, T3>, TAnswer>(
            section,
            new Answered<T0, T1, T2, T3, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer)
        );

    /// <summary>This seed with its outcome of 5 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer
    ) =>
        new AnsweredSeed<OneOf<T0, T1, T2, T3, T4>, TAnswer>(
            origin,
            new Answered<T0, T1, T2, T3, T4, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer)
        );

    /// <summary>This section settled, its outcome of 5 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4>, OneOf<T0, T1, T2, T3, T4>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer
    ) =>
        new AnsweredSeed<OneOf<T0, T1, T2, T3, T4>, TAnswer>(
            section,
            new Answered<T0, T1, T2, T3, T4, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer)
        );

    /// <summary>This seed with its outcome of 6 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer
    ) =>
        new AnsweredSeed<OneOf<T0, T1, T2, T3, T4, T5>, TAnswer>(
            origin,
            new Answered<T0, T1, T2, T3, T4, T5, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer)
        );

    /// <summary>This section settled, its outcome of 6 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5>, OneOf<T0, T1, T2, T3, T4, T5>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer
    ) =>
        new AnsweredSeed<OneOf<T0, T1, T2, T3, T4, T5>, TAnswer>(
            section,
            new Answered<T0, T1, T2, T3, T4, T5, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer)
        );

    /// <summary>This seed with its outcome of 7 cases answered by the function of the case that matches it.</summary>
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
        new AnsweredSeed<OneOf<T0, T1, T2, T3, T4, T5, T6>, TAnswer>(
            origin,
            new Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer)
        );

    /// <summary>This section settled, its outcome of 7 cases answered by the function of the case that matches it.</summary>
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
        new AnsweredSeed<OneOf<T0, T1, T2, T3, T4, T5, T6>, TAnswer>(
            section,
            new Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer)
        );

    /// <summary>This seed with its outcome of 8 cases answered by the function of the case that matches it.</summary>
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
        new AnsweredSeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>, TAnswer>(
            origin,
            new Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer)
        );

    /// <summary>This section settled, its outcome of 8 cases answered by the function of the case that matches it.</summary>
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
        new AnsweredSeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>, TAnswer>(
            section,
            new Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer)
        );

    /// <summary>This seed with its outcome of 9 cases answered by the function of the case that matches it.</summary>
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
        new AnsweredSeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>, TAnswer>(
            origin,
            new Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer, case8AsAnswer)
        );

    /// <summary>This section settled, its outcome of 9 cases answered by the function of the case that matches it.</summary>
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
        new AnsweredSeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>, TAnswer>(
            section,
            new Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer, case8AsAnswer)
        );

    // The one place a smart runs what it wraps, and ELV14 and STRICT1025 are switched off around it alone: .Yield with an
    // answer for each case is .Answered(...).Yield() said at once, for the edge that turns an outcome into
    // its reply. ADR 0002, docs/adr/0002-the-rules-ship-as-their-own-package.md, records why.
#pragma warning disable ELV14, STRICT1025

    /// <summary>This seed yielded, its outcome of 2 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, TAnswer>(
        this ISeed<OneOf<T0, T1>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 2 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, TAnswer>(
        this ISection<OneOf<T0, T1>, OneOf<T0, T1>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer)
            .Yield();

    /// <summary>This seed yielded, its outcome of 3 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, TAnswer>(
        this ISeed<OneOf<T0, T1, T2>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 3 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, TAnswer>(
        this ISection<OneOf<T0, T1, T2>, OneOf<T0, T1, T2>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer)
            .Yield();

    /// <summary>This seed yielded, its outcome of 4 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 4 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3>, OneOf<T0, T1, T2, T3>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer)
            .Yield();

    /// <summary>This seed yielded, its outcome of 5 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 5 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4>, OneOf<T0, T1, T2, T3, T4>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer)
            .Yield();

    /// <summary>This seed yielded, its outcome of 6 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 6 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5>, OneOf<T0, T1, T2, T3, T4, T5>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer)
            .Yield();

    /// <summary>This seed yielded, its outcome of 7 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6>> origin,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 7 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6>, OneOf<T0, T1, T2, T3, T4, T5, T6>> section,
        Func<T0, TAnswer> case0AsAnswer,
        Func<T1, TAnswer> case1AsAnswer,
        Func<T2, TAnswer> case2AsAnswer,
        Func<T3, TAnswer> case3AsAnswer,
        Func<T4, TAnswer> case4AsAnswer,
        Func<T5, TAnswer> case5AsAnswer,
        Func<T6, TAnswer> case6AsAnswer
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer)
            .Yield();

    /// <summary>This seed yielded, its outcome of 8 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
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
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 8 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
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
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer)
            .Yield();

    /// <summary>This seed yielded, its outcome of 9 cases answered by the function of the case that matches it.</summary>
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
        Func<T8, TAnswer> case8AsAnswer
    ) =>
        origin.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer, case8AsAnswer)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 9 cases answered by the function of the case that matches it.</summary>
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
        Func<T8, TAnswer> case8AsAnswer
    ) =>
        section.Answered(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer, case8AsAnswer)
            .Yield();
#pragma warning restore ELV14, STRICT1025
}
