using OneOf;

namespace Eluvion.Craft;

/// <summary>The answer to an outcome of 2 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, TAnswer>(
    Func<T0, TAnswer> on0,
    Func<T1, TAnswer> on1
) : CraftEnvelope<OneOf<T0, T1>, TAnswer>(outcome =>
    outcome.Match(on0, on1)
)
{ }

/// <summary>The answer to an outcome of 3 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, T2, TAnswer>(
    Func<T0, TAnswer> on0,
    Func<T1, TAnswer> on1,
    Func<T2, TAnswer> on2
) : CraftEnvelope<OneOf<T0, T1, T2>, TAnswer>(outcome =>
    outcome.Match(on0, on1, on2)
)
{ }

/// <summary>The answer to an outcome of 4 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, T2, T3, TAnswer>(
    Func<T0, TAnswer> on0,
    Func<T1, TAnswer> on1,
    Func<T2, TAnswer> on2,
    Func<T3, TAnswer> on3
) : CraftEnvelope<OneOf<T0, T1, T2, T3>, TAnswer>(outcome =>
    outcome.Match(on0, on1, on2, on3)
)
{ }

/// <summary>The answer to an outcome of 5 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, T2, T3, T4, TAnswer>(
    Func<T0, TAnswer> on0,
    Func<T1, TAnswer> on1,
    Func<T2, TAnswer> on2,
    Func<T3, TAnswer> on3,
    Func<T4, TAnswer> on4
) : CraftEnvelope<OneOf<T0, T1, T2, T3, T4>, TAnswer>(outcome =>
    outcome.Match(on0, on1, on2, on3, on4)
)
{ }

/// <summary>The answer to an outcome of 6 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, T2, T3, T4, T5, TAnswer>(
    Func<T0, TAnswer> on0,
    Func<T1, TAnswer> on1,
    Func<T2, TAnswer> on2,
    Func<T3, TAnswer> on3,
    Func<T4, TAnswer> on4,
    Func<T5, TAnswer> on5
) : CraftEnvelope<OneOf<T0, T1, T2, T3, T4, T5>, TAnswer>(outcome =>
    outcome.Match(on0, on1, on2, on3, on4, on5)
)
{ }

/// <summary>The answer to an outcome of 7 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, T2, T3, T4, T5, T6, TAnswer>(
    Func<T0, TAnswer> on0,
    Func<T1, TAnswer> on1,
    Func<T2, TAnswer> on2,
    Func<T3, TAnswer> on3,
    Func<T4, TAnswer> on4,
    Func<T5, TAnswer> on5,
    Func<T6, TAnswer> on6
) : CraftEnvelope<OneOf<T0, T1, T2, T3, T4, T5, T6>, TAnswer>(outcome =>
    outcome.Match(on0, on1, on2, on3, on4, on5, on6)
)
{ }

/// <summary>The answer to an outcome of 8 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, T2, T3, T4, T5, T6, T7, TAnswer>(
    Func<T0, TAnswer> on0,
    Func<T1, TAnswer> on1,
    Func<T2, TAnswer> on2,
    Func<T3, TAnswer> on3,
    Func<T4, TAnswer> on4,
    Func<T5, TAnswer> on5,
    Func<T6, TAnswer> on6,
    Func<T7, TAnswer> on7
) : CraftEnvelope<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>, TAnswer>(outcome =>
    outcome.Match(on0, on1, on2, on3, on4, on5, on6, on7)
)
{ }

/// <summary>The answer to an outcome of 9 cases, given by the function of its case that matches it.</summary>
public sealed class Answered<T0, T1, T2, T3, T4, T5, T6, T7, T8, TAnswer>(
    Func<T0, TAnswer> on0,
    Func<T1, TAnswer> on1,
    Func<T2, TAnswer> on2,
    Func<T3, TAnswer> on3,
    Func<T4, TAnswer> on4,
    Func<T5, TAnswer> on5,
    Func<T6, TAnswer> on6,
    Func<T7, TAnswer> on7,
    Func<T8, TAnswer> on8
) : CraftEnvelope<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>, TAnswer>(outcome =>
    outcome.Match(on0, on1, on2, on3, on4, on5, on6, on7, on8)
)
{ }
