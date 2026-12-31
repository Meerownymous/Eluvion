using OneOf;

namespace Eluvion.Effect;

/// <summary>Effect on an outcome of two cases, with one effect for each case.</summary>
public sealed class Cases<T0, T1>(
    Func<T0, IEffect<T0>> case0AsEffect,
    Func<T1, IEffect<T1>> case1AsEffect
) : EffectEnvelope<OneOf<T0, T1>>(
    (oneOf, cancel) => oneOf.Match(
        t0 =>
            case0AsEffect(t0)
                .Act(t0, cancel),
        t1 =>
            case1AsEffect(t1)
                .Act(t1, cancel)
    )
)
{ }

/// <summary>Effect on an outcome of three cases, with one effect for each case.</summary>
public sealed class Cases<T0, T1, T2>(
    Func<T0, IEffect<T0>> case0AsEffect,
    Func<T1, IEffect<T1>> case1AsEffect,
    Func<T2, IEffect<T2>> case2AsEffect
) : EffectEnvelope<OneOf<T0, T1, T2>>(
    (oneOf, cancel) => oneOf.Match(
        t0 =>
            case0AsEffect(t0)
                .Act(t0, cancel),
        t1 =>
            case1AsEffect(t1)
                .Act(t1, cancel),
        t2 =>
            case2AsEffect(t2)
                .Act(t2, cancel)
    )
)
{ }

/// <summary>Effect on an outcome of four cases, with one effect for each case.</summary>
public sealed class Cases<T0, T1, T2, T3>(
    Func<T0, IEffect<T0>> case0AsEffect,
    Func<T1, IEffect<T1>> case1AsEffect,
    Func<T2, IEffect<T2>> case2AsEffect,
    Func<T3, IEffect<T3>> case3AsEffect
) : EffectEnvelope<OneOf<T0, T1, T2, T3>>(
    (oneOf, cancel) => oneOf.Match(
        t0 =>
            case0AsEffect(t0)
                .Act(t0, cancel),
        t1 =>
            case1AsEffect(t1)
                .Act(t1, cancel),
        t2 =>
            case2AsEffect(t2)
                .Act(t2, cancel),
        t3 =>
            case3AsEffect(t3)
                .Act(t3, cancel)
    )
)
{ }

/// <summary>Effect on an outcome of five cases, with one effect for each case.</summary>
public sealed class Cases<T0, T1, T2, T3, T4>(
    Func<T0, IEffect<T0>> case0AsEffect,
    Func<T1, IEffect<T1>> case1AsEffect,
    Func<T2, IEffect<T2>> case2AsEffect,
    Func<T3, IEffect<T3>> case3AsEffect,
    Func<T4, IEffect<T4>> case4AsEffect
) : EffectEnvelope<OneOf<T0, T1, T2, T3, T4>>(
    (oneOf, cancel) => oneOf.Match(
        t0 =>
            case0AsEffect(t0)
                .Act(t0, cancel),
        t1 =>
            case1AsEffect(t1)
                .Act(t1, cancel),
        t2 =>
            case2AsEffect(t2)
                .Act(t2, cancel),
        t3 =>
            case3AsEffect(t3)
                .Act(t3, cancel),
        t4 =>
            case4AsEffect(t4)
                .Act(t4, cancel)
    )
)
{ }

/// <summary>Effect on an outcome of six cases, with one effect for each case.</summary>
public sealed class Cases<T0, T1, T2, T3, T4, T5>(
    Func<T0, IEffect<T0>> case0AsEffect,
    Func<T1, IEffect<T1>> case1AsEffect,
    Func<T2, IEffect<T2>> case2AsEffect,
    Func<T3, IEffect<T3>> case3AsEffect,
    Func<T4, IEffect<T4>> case4AsEffect,
    Func<T5, IEffect<T5>> case5AsEffect
) : EffectEnvelope<OneOf<T0, T1, T2, T3, T4, T5>>(
    (oneOf, cancel) => oneOf.Match(
        t0 =>
            case0AsEffect(t0)
                .Act(t0, cancel),
        t1 =>
            case1AsEffect(t1)
                .Act(t1, cancel),
        t2 =>
            case2AsEffect(t2)
                .Act(t2, cancel),
        t3 =>
            case3AsEffect(t3)
                .Act(t3, cancel),
        t4 =>
            case4AsEffect(t4)
                .Act(t4, cancel),
        t5 =>
            case5AsEffect(t5)
                .Act(t5, cancel)
    )
)
{ }

/// <summary>Effect on an outcome of seven cases, with one effect for each case.</summary>
public sealed class Cases<T0, T1, T2, T3, T4, T5, T6>(
    Func<T0, IEffect<T0>> case0AsEffect,
    Func<T1, IEffect<T1>> case1AsEffect,
    Func<T2, IEffect<T2>> case2AsEffect,
    Func<T3, IEffect<T3>> case3AsEffect,
    Func<T4, IEffect<T4>> case4AsEffect,
    Func<T5, IEffect<T5>> case5AsEffect,
    Func<T6, IEffect<T6>> case6AsEffect
) : EffectEnvelope<OneOf<T0, T1, T2, T3, T4, T5, T6>>(
    (oneOf, cancel) => oneOf.Match(
        t0 =>
            case0AsEffect(t0)
                .Act(t0, cancel),
        t1 =>
            case1AsEffect(t1)
                .Act(t1, cancel),
        t2 =>
            case2AsEffect(t2)
                .Act(t2, cancel),
        t3 =>
            case3AsEffect(t3)
                .Act(t3, cancel),
        t4 =>
            case4AsEffect(t4)
                .Act(t4, cancel),
        t5 =>
            case5AsEffect(t5)
                .Act(t5, cancel),
        t6 =>
            case6AsEffect(t6)
                .Act(t6, cancel)
    )
)
{ }

/// <summary>Effect on an outcome of eight cases, with one effect for each case.</summary>
public sealed class Cases<T0, T1, T2, T3, T4, T5, T6, T7>(
    Func<T0, IEffect<T0>> case0AsEffect,
    Func<T1, IEffect<T1>> case1AsEffect,
    Func<T2, IEffect<T2>> case2AsEffect,
    Func<T3, IEffect<T3>> case3AsEffect,
    Func<T4, IEffect<T4>> case4AsEffect,
    Func<T5, IEffect<T5>> case5AsEffect,
    Func<T6, IEffect<T6>> case6AsEffect,
    Func<T7, IEffect<T7>> case7AsEffect
) : EffectEnvelope<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>>(
    (oneOf, cancel) => oneOf.Match(
        t0 =>
            case0AsEffect(t0)
                .Act(t0, cancel),
        t1 =>
            case1AsEffect(t1)
                .Act(t1, cancel),
        t2 =>
            case2AsEffect(t2)
                .Act(t2, cancel),
        t3 =>
            case3AsEffect(t3)
                .Act(t3, cancel),
        t4 =>
            case4AsEffect(t4)
                .Act(t4, cancel),
        t5 =>
            case5AsEffect(t5)
                .Act(t5, cancel),
        t6 =>
            case6AsEffect(t6)
                .Act(t6, cancel),
        t7 =>
            case7AsEffect(t7)
                .Act(t7, cancel)
    )
)
{ }

/// <summary>Effect on an outcome of nine cases, with one effect for each case.</summary>
public sealed class Cases<T0, T1, T2, T3, T4, T5, T6, T7, T8>(
    Func<T0, IEffect<T0>> case0AsEffect,
    Func<T1, IEffect<T1>> case1AsEffect,
    Func<T2, IEffect<T2>> case2AsEffect,
    Func<T3, IEffect<T3>> case3AsEffect,
    Func<T4, IEffect<T4>> case4AsEffect,
    Func<T5, IEffect<T5>> case5AsEffect,
    Func<T6, IEffect<T6>> case6AsEffect,
    Func<T7, IEffect<T7>> case7AsEffect,
    Func<T8, IEffect<T8>> case8AsEffect
) : EffectEnvelope<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>>(
    (oneOf, cancel) => oneOf.Match(
        t0 =>
            case0AsEffect(t0)
                .Act(t0, cancel),
        t1 =>
            case1AsEffect(t1)
                .Act(t1, cancel),
        t2 =>
            case2AsEffect(t2)
                .Act(t2, cancel),
        t3 =>
            case3AsEffect(t3)
                .Act(t3, cancel),
        t4 =>
            case4AsEffect(t4)
                .Act(t4, cancel),
        t5 =>
            case5AsEffect(t5)
                .Act(t5, cancel),
        t6 =>
            case6AsEffect(t6)
                .Act(t6, cancel),
        t7 =>
            case7AsEffect(t7)
                .Act(t7, cancel),
        t8 =>
            case8AsEffect(t8)
                .Act(t8, cancel)
    )
)
{ }
