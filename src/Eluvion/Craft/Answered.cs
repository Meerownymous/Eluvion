using OneOf;

namespace Eluvion.Craft;

/// <summary>Answer to an outcome with 2 cases, made by the function for the case that occurred.</summary>
public sealed class Answered<T0, T1, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer
) : CraftEnvelope<OneOf<T0, T1>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer)
)
{ }

/// <summary>Answer to an outcome with 3 cases, made by the function for the case that occurred.</summary>
public sealed class Answered<T0, T1, T2, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer,
    Func<T2, TAnswer> case2AsAnswer
) : CraftEnvelope<OneOf<T0, T1, T2>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer, case2AsAnswer)
)
{ }

/// <summary>Answer to an outcome with 4 cases, made by the function for the case that occurred.</summary>
public sealed class Answered<T0, T1, T2, T3, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer,
    Func<T2, TAnswer> case2AsAnswer,
    Func<T3, TAnswer> case3AsAnswer
) : CraftEnvelope<OneOf<T0, T1, T2, T3>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer)
)
{ }

/// <summary>Answer to an outcome with 5 cases, made by the function for the case that occurred.</summary>
public sealed class Answered<T0, T1, T2, T3, T4, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer,
    Func<T2, TAnswer> case2AsAnswer,
    Func<T3, TAnswer> case3AsAnswer,
    Func<T4, TAnswer> case4AsAnswer
) : CraftEnvelope<OneOf<T0, T1, T2, T3, T4>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer)
)
{ }

/// <summary>Answer to an outcome with 6 cases, made by the function for the case that occurred.</summary>
public sealed class Answered<T0, T1, T2, T3, T4, T5, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer,
    Func<T2, TAnswer> case2AsAnswer,
    Func<T3, TAnswer> case3AsAnswer,
    Func<T4, TAnswer> case4AsAnswer,
    Func<T5, TAnswer> case5AsAnswer
) : CraftEnvelope<OneOf<T0, T1, T2, T3, T4, T5>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer)
)
{ }

/// <summary>Answer to an outcome with 7 cases, made by the function for the case that occurred.</summary>
public sealed class Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer,
    Func<T2, TAnswer> case2AsAnswer,
    Func<T3, TAnswer> case3AsAnswer,
    Func<T4, TAnswer> case4AsAnswer,
    Func<T5, TAnswer> case5AsAnswer,
    Func<T6, TAnswer> case6AsAnswer
) : CraftEnvelope<OneOf<T0, T1, T2, T3, T4, T5, T6>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer)
)
{ }

/// <summary>Answer to an outcome with 8 cases, made by the function for the case that occurred.</summary>
public sealed class Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer,
    Func<T2, TAnswer> case2AsAnswer,
    Func<T3, TAnswer> case3AsAnswer,
    Func<T4, TAnswer> case4AsAnswer,
    Func<T5, TAnswer> case5AsAnswer,
    Func<T6, TAnswer> case6AsAnswer,
    Func<T7, TAnswer> case7AsAnswer
) : CraftEnvelope<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer)
)
{ }

/// <summary>Answer to an outcome with 9 cases, made by the function for the case that occurred.</summary>
public sealed class Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer,
    Func<T2, TAnswer> case2AsAnswer,
    Func<T3, TAnswer> case3AsAnswer,
    Func<T4, TAnswer> case4AsAnswer,
    Func<T5, TAnswer> case5AsAnswer,
    Func<T6, TAnswer> case6AsAnswer,
    Func<T7, TAnswer> case7AsAnswer,
    Func<T8, TAnswer> case8AsAnswer
) : CraftEnvelope<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer, case4AsAnswer, case5AsAnswer, case6AsAnswer, case7AsAnswer, case8AsAnswer)
)
{ }
