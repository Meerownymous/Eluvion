using OneOf;

namespace Eluvion.Craft;

/// <summary>The answer to an outcome of 2 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer
) : CraftEnvelope<OneOf<T0, T1>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer)
)
{ }

/// <summary>The answer to an outcome of 3 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, T2, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer,
    Func<T2, TAnswer> case2AsAnswer
) : CraftEnvelope<OneOf<T0, T1, T2>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer, case2AsAnswer)
)
{ }

/// <summary>The answer to an outcome of 4 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, T2, T3, TAnswer>(
    Func<T0, TAnswer> case0AsAnswer,
    Func<T1, TAnswer> case1AsAnswer,
    Func<T2, TAnswer> case2AsAnswer,
    Func<T3, TAnswer> case3AsAnswer
) : CraftEnvelope<OneOf<T0, T1, T2, T3>, TAnswer>(outcome =>
    outcome.Match(case0AsAnswer, case1AsAnswer, case2AsAnswer, case3AsAnswer)
)
{ }

/// <summary>The answer to an outcome of 5 cases, given by the function of its case that matches it.</summary>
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

/// <summary>The answer to an outcome of 6 cases, given by the function of its case that matches it.</summary>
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

/// <summary>The answer to an outcome of 7 cases, given by the function of its case that matches it.</summary>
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

/// <summary>The answer to an outcome of 8 cases, given by the function of its case that matches it.</summary>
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

/// <summary>The answer to an outcome of 9 cases, given by the function of its case that matches it.</summary>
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
