using Eluvion.Craft;
using OneOf;

namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>This seed with its outcome of 2 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, TAnswer>(
        this ISeed<OneOf<T0, T1>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1
    ) =>
        origin.Craft(
            new Answered<T0, T1, TAnswer>(on0, on1)
        );

    /// <summary>This section settled, its outcome of 2 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, TAnswer>(
        this ISection<OneOf<T0, T1>, OneOf<T0, T1>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1
    ) =>
        section.Settled()
            .Answered(on0, on1);

    /// <summary>This seed with its outcome of 3 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, TAnswer>(
        this ISeed<OneOf<T0, T1, T2>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2
    ) =>
        origin.Craft(
            new Answered<T0, T1, T2, TAnswer>(on0, on1, on2)
        );

    /// <summary>This section settled, its outcome of 3 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, TAnswer>(
        this ISection<OneOf<T0, T1, T2>, OneOf<T0, T1, T2>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2
    ) =>
        section.Settled()
            .Answered(on0, on1, on2);

    /// <summary>This seed with its outcome of 4 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3
    ) =>
        origin.Craft(
            new Answered<T0, T1, T2, T3, TAnswer>(on0, on1, on2, on3)
        );

    /// <summary>This section settled, its outcome of 4 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3>, OneOf<T0, T1, T2, T3>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3
    ) =>
        section.Settled()
            .Answered(on0, on1, on2, on3);

    /// <summary>This seed with its outcome of 5 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4
    ) =>
        origin.Craft(
            new Answered<T0, T1, T2, T3, T4, TAnswer>(on0, on1, on2, on3, on4)
        );

    /// <summary>This section settled, its outcome of 5 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4>, OneOf<T0, T1, T2, T3, T4>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4
    ) =>
        section.Settled()
            .Answered(on0, on1, on2, on3, on4);

    /// <summary>This seed with its outcome of 6 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5
    ) =>
        origin.Craft(
            new Answered<T0, T1, T2, T3, T4, T5, TAnswer>(on0, on1, on2, on3, on4, on5)
        );

    /// <summary>This section settled, its outcome of 6 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5>, OneOf<T0, T1, T2, T3, T4, T5>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5
    ) =>
        section.Settled()
            .Answered(on0, on1, on2, on3, on4, on5);

    /// <summary>This seed with its outcome of 7 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6
    ) =>
        origin.Craft(
            new Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(on0, on1, on2, on3, on4, on5, on6)
        );

    /// <summary>This section settled, its outcome of 7 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6>, OneOf<T0, T1, T2, T3, T4, T5, T6>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6
    ) =>
        section.Settled()
            .Answered(on0, on1, on2, on3, on4, on5, on6);

    /// <summary>This seed with its outcome of 8 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6,
        Func<T7, TAnswer> on7
    ) =>
        origin.Craft(
            new Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(on0, on1, on2, on3, on4, on5, on6, on7)
        );

    /// <summary>This section settled, its outcome of 8 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>, OneOf<T0, T1, T2, T3, T4, T5, T6, T7>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6,
        Func<T7, TAnswer> on7
    ) =>
        section.Settled()
            .Answered(on0, on1, on2, on3, on4, on5, on6, on7);

    /// <summary>This seed with its outcome of 9 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6,
        Func<T7, TAnswer> on7,
        Func<T8, TAnswer> on8
    ) =>
        origin.Craft(
            new Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(on0, on1, on2, on3, on4, on5, on6, on7, on8)
        );

    /// <summary>This section settled, its outcome of 9 cases answered by the function of the case that matches it.</summary>
    public static ISeed<TAnswer> Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6,
        Func<T7, TAnswer> on7,
        Func<T8, TAnswer> on8
    ) =>
        section.Settled()
            .Answered(on0, on1, on2, on3, on4, on5, on6, on7, on8);

    // The one place a smart runs what it wraps, and ELV14 is switched off around it alone: .Yield with an
    // answer for each case is .Answered(...).Yield() said at once, for the edge that turns an outcome into
    // its reply. See the guide, under Smarts.
#pragma warning disable ELV14

    /// <summary>This seed yielded, its outcome of 2 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, TAnswer>(
        this ISeed<OneOf<T0, T1>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1
    ) =>
        origin.Answered(on0, on1)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 2 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, TAnswer>(
        this ISection<OneOf<T0, T1>, OneOf<T0, T1>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1
    ) =>
        section.Answered(on0, on1)
            .Yield();

    /// <summary>This seed yielded, its outcome of 3 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, TAnswer>(
        this ISeed<OneOf<T0, T1, T2>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2
    ) =>
        origin.Answered(on0, on1, on2)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 3 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, TAnswer>(
        this ISection<OneOf<T0, T1, T2>, OneOf<T0, T1, T2>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2
    ) =>
        section.Answered(on0, on1, on2)
            .Yield();

    /// <summary>This seed yielded, its outcome of 4 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3
    ) =>
        origin.Answered(on0, on1, on2, on3)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 4 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3>, OneOf<T0, T1, T2, T3>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3
    ) =>
        section.Answered(on0, on1, on2, on3)
            .Yield();

    /// <summary>This seed yielded, its outcome of 5 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4
    ) =>
        origin.Answered(on0, on1, on2, on3, on4)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 5 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4>, OneOf<T0, T1, T2, T3, T4>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4
    ) =>
        section.Answered(on0, on1, on2, on3, on4)
            .Yield();

    /// <summary>This seed yielded, its outcome of 6 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5
    ) =>
        origin.Answered(on0, on1, on2, on3, on4, on5)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 6 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5>, OneOf<T0, T1, T2, T3, T4, T5>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5
    ) =>
        section.Answered(on0, on1, on2, on3, on4, on5)
            .Yield();

    /// <summary>This seed yielded, its outcome of 7 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6
    ) =>
        origin.Answered(on0, on1, on2, on3, on4, on5, on6)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 7 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6>, OneOf<T0, T1, T2, T3, T4, T5, T6>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6
    ) =>
        section.Answered(on0, on1, on2, on3, on4, on5, on6)
            .Yield();

    /// <summary>This seed yielded, its outcome of 8 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6,
        Func<T7, TAnswer> on7
    ) =>
        origin.Answered(on0, on1, on2, on3, on4, on5, on6, on7)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 8 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>, OneOf<T0, T1, T2, T3, T4, T5, T6, T7>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6,
        Func<T7, TAnswer> on7
    ) =>
        section.Answered(on0, on1, on2, on3, on4, on5, on6, on7)
            .Yield();

    /// <summary>This seed yielded, its outcome of 9 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6,
        Func<T7, TAnswer> on7,
        Func<T8, TAnswer> on8
    ) =>
        origin.Answered(on0, on1, on2, on3, on4, on5, on6, on7, on8)
            .Yield();

    /// <summary>This section settled and yielded, its outcome of 9 cases answered by the function of the case that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>, OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6,
        Func<T7, TAnswer> on7,
        Func<T8, TAnswer> on8
    ) =>
        section.Answered(on0, on1, on2, on3, on4, on5, on6, on7, on8)
            .Yield();
#pragma warning restore ELV14
}
