using OneOf;

namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>This seed yielded, its outcome answered by the function of its 2 cases that matches it.</summary>
    public static async Task<TAnswer> Yield<T0, T1, TAnswer>(
        this ISeed<OneOf<T0, T1>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1
    ) =>
        (await origin.Yield())
            .Match(on0, on1);

    /// <summary>This section settled and yielded, its outcome answered by the function of its 2 cases that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, TAnswer>(
        this ISection<OneOf<T0, T1>, OneOf<T0, T1>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1
    ) =>
        section.Settled()
            .Yield(on0, on1);

    /// <summary>This seed yielded, its outcome answered by the function of its 3 cases that matches it.</summary>
    public static async Task<TAnswer> Yield<T0, T1, T2, TAnswer>(
        this ISeed<OneOf<T0, T1, T2>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2
    ) =>
        (await origin.Yield())
            .Match(on0, on1, on2);

    /// <summary>This section settled and yielded, its outcome answered by the function of its 3 cases that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, TAnswer>(
        this ISection<OneOf<T0, T1, T2>, OneOf<T0, T1, T2>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2
    ) =>
        section.Settled()
            .Yield(on0, on1, on2);

    /// <summary>This seed yielded, its outcome answered by the function of its 4 cases that matches it.</summary>
    public static async Task<TAnswer> Yield<T0, T1, T2, T3, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3
    ) =>
        (await origin.Yield())
            .Match(on0, on1, on2, on3);

    /// <summary>This section settled and yielded, its outcome answered by the function of its 4 cases that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3>, OneOf<T0, T1, T2, T3>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3
    ) =>
        section.Settled()
            .Yield(on0, on1, on2, on3);

    /// <summary>This seed yielded, its outcome answered by the function of its 5 cases that matches it.</summary>
    public static async Task<TAnswer> Yield<T0, T1, T2, T3, T4, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4
    ) =>
        (await origin.Yield())
            .Match(on0, on1, on2, on3, on4);

    /// <summary>This section settled and yielded, its outcome answered by the function of its 5 cases that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4>, OneOf<T0, T1, T2, T3, T4>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4
    ) =>
        section.Settled()
            .Yield(on0, on1, on2, on3, on4);

    /// <summary>This seed yielded, its outcome answered by the function of its 6 cases that matches it.</summary>
    public static async Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5
    ) =>
        (await origin.Yield())
            .Match(on0, on1, on2, on3, on4, on5);

    /// <summary>This section settled and yielded, its outcome answered by the function of its 6 cases that matches it.</summary>
    public static Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, TAnswer>(
        this ISection<OneOf<T0, T1, T2, T3, T4, T5>, OneOf<T0, T1, T2, T3, T4, T5>> section,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5
    ) =>
        section.Settled()
            .Yield(on0, on1, on2, on3, on4, on5);

    /// <summary>This seed yielded, its outcome answered by the function of its 7 cases that matches it.</summary>
    public static async Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
        this ISeed<OneOf<T0, T1, T2, T3, T4, T5, T6>> origin,
        Func<T0, TAnswer> on0,
        Func<T1, TAnswer> on1,
        Func<T2, TAnswer> on2,
        Func<T3, TAnswer> on3,
        Func<T4, TAnswer> on4,
        Func<T5, TAnswer> on5,
        Func<T6, TAnswer> on6
    ) =>
        (await origin.Yield())
            .Match(on0, on1, on2, on3, on4, on5, on6);

    /// <summary>This section settled and yielded, its outcome answered by the function of its 7 cases that matches it.</summary>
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
        section.Settled()
            .Yield(on0, on1, on2, on3, on4, on5, on6);

    /// <summary>This seed yielded, its outcome answered by the function of its 8 cases that matches it.</summary>
    public static async Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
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
        (await origin.Yield())
            .Match(on0, on1, on2, on3, on4, on5, on6, on7);

    /// <summary>This section settled and yielded, its outcome answered by the function of its 8 cases that matches it.</summary>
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
        section.Settled()
            .Yield(on0, on1, on2, on3, on4, on5, on6, on7);

    /// <summary>This seed yielded, its outcome answered by the function of its 9 cases that matches it.</summary>
    public static async Task<TAnswer> Yield<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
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
        (await origin.Yield())
            .Match(on0, on1, on2, on3, on4, on5, on6, on7, on8);

    /// <summary>This section settled and yielded, its outcome answered by the function of its 9 cases that matches it.</summary>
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
        section.Settled()
            .Yield(on0, on1, on2, on3, on4, on5, on6, on7, on8);
}
