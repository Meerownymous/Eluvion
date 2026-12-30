using OneOf;

namespace Apia;

/// <summary>
/// Fluent way to chain and match unfinished tasks, so that a single await is enough: <c>await
/// branch.Save(tag).Then(branch.Commit)</c>.
/// </summary>
public static class OutcomeSmarts
{
#pragma warning disable SNIP1025_InstantiatingSmart

    /// <summary>Next step, which starts when this one is done.</summary>
    public static async Task Then(this Task done, Func<Task> next)
    {
        await done;
        await next();
    }

    /// <summary>Outcome of the next step, which starts when this one is done.</summary>
    public static async Task<TOutcome> Then<TOutcome>(this Task done, Func<Task<TOutcome>> next)
    {
        await done;
        return await next();
    }

    /// <summary>Answer for the case that the outcome turns out to be.</summary>
    public static async Task<TResult> Match<T0, T1, TResult>(
        this Task<OneOf<T0, T1>> outcome, Func<T0, TResult> first, Func<T1, TResult> second
    ) =>
        (await outcome).Match(first, second);

    /// <summary>Answer for the case that the outcome turns out to be.</summary>
    public static async Task<TResult> Match<T0, T1, T2, TResult>(
        this Task<OneOf<T0, T1, T2>> outcome, Func<T0, TResult> first, Func<T1, TResult> second, Func<T2, TResult> third
    ) =>
        (await outcome).Match(first, second, third);

    /// <summary>Answer for the case that the outcome turns out to be.</summary>
    public static async Task<TResult> Match<T0, T1, T2, T3, TResult>(
        this Task<OneOf<T0, T1, T2, T3>> outcome,
        Func<T0, TResult> first,
        Func<T1, TResult> second,
        Func<T2, TResult> third,
        Func<T3, TResult> fourth
    ) =>
        (await outcome).Match(first, second, third, fourth);

    /// <summary>Answer for the case that the outcome turns out to be.</summary>
    public static async Task<TResult> Match<T0, T1, T2, T3, T4, TResult>(
        this Task<OneOf<T0, T1, T2, T3, T4>> outcome,
        Func<T0, TResult> first,
        Func<T1, TResult> second,
        Func<T2, TResult> third,
        Func<T3, TResult> fourth,
        Func<T4, TResult> fifth
    ) =>
        (await outcome).Match(first, second, third, fourth, fifth);

    /// <summary>Runs the action for the case that the outcome turns out to be.</summary>
    public static async Task Switch<T0, T1>(this Task<OneOf<T0, T1>> outcome, Action<T0> first, Action<T1> second) =>
        (await outcome).Switch(first, second);

#pragma warning restore SNIP1025_InstantiatingSmart
}
