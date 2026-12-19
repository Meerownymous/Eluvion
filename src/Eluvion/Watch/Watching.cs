namespace Eluvion.Watch;

/// <summary>
/// The watch of the run in progress and the passages the envelopes hand it. It is the one state in
/// the library that is not handed through a constructor, because a watch reaches every step of a
/// chain that was built without one; see docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md.
/// </summary>
public static class Watching
{
    private static readonly AsyncLocal<IEffect<Passage>?> Current = new();

    /// <summary>The given run, every envelope in it handing the given watch its passages.</summary>
    public static async Task<T> During<T>(IEffect<Passage> watch, Func<Task<T>> run)
    {
        Current.Value = watch;
        return await run();
    }

    /// <summary>
    /// From here on, every envelope run in the flow that asks hands the given watch its passages, until the
    /// returned stretch is disposed: a run watched over a stretch of code rather than wrapped as a seed.
    /// </summary>
    public static IDisposable Over(IEffect<Passage> watch)
    {
        var before = Current.Value;
        Current.Value = watch;
        return new Stretch(() => Current.Value = before);
    }

    /// <summary>The value the given yield hands out, noted as yielded by the given step.</summary>
    public static Task<T> Yielded<T>(object step, Func<Task<T>> yield) =>
        Current.Value is { } watch ? Noted(watch, step, yield) : yield();

    /// <summary>The value the given craft hands out, its input noted as taken and its output as yielded.</summary>
    public static Task<TOut> Crafted<TIn, TOut>(object step, TIn ipt, Func<Task<TOut>> craft) =>
        Current.Value is { } watch ? Taken(watch, step, ipt, craft) : craft();

    /// <summary>The given act, noted as done by the given step on the given value.</summary>
    public static Task Acted<T>(object step, T ipt, Func<Task> act) =>
        Current.Value is { } watch ? Done(watch, step, Deed.Acted, ipt, act) : act();

    /// <summary>The given firing, noted as done by the given step.</summary>
    public static Task Fired(object step, Func<Task> fire) =>
        Current.Value is { } watch ? Done(watch, step, Deed.Fired, string.Empty, fire) : fire();

    /// <summary>The given values, each noted as spawned by the given step as it is handed on.</summary>
    public static IAsyncEnumerable<T> Spawned<T>(object step, IAsyncEnumerable<T> values) =>
        Current.Value is { } watch ? Counted(watch, step, values) : values;

    private static async Task<T> Noted<T>(IEffect<Passage> watch, object step, Func<Task<T>> yield)
    {
        var value = await Run(watch, step, yield);
        await Told(
            watch,
            new Passage(
                step,
                Deed.Yielded,
                Boxed(value)
            )
        );
        return value;
    }

    private static async Task<TOut> Taken<TIn, TOut>(IEffect<Passage> watch, object step, TIn ipt, Func<Task<TOut>> craft)
    {
        await Told(
            watch,
            new Passage(
                step,
                Deed.Took,
                Boxed(ipt)
            )
        );
        return await Noted(watch, step, craft);
    }

    private static async Task Done<T>(IEffect<Passage> watch, object step, Deed deed, T value, Func<Task> act)
    {
        await Run(watch, step, async () => { await act(); return 0; });
        await Told(
            watch,
            new Passage(
                step,
                deed,
                Boxed(value)
            )
        );
    }

    private static async IAsyncEnumerable<T> Counted<T>(IEffect<Passage> watch, object step, IAsyncEnumerable<T> values)
    {
        await foreach (var value in values)
        {
            await Told(
                watch,
                new Passage(
                    step,
                    Deed.Spawned,
                    Boxed(value)
                )
            );
            yield return value;
        }
    }

    // what the step hands out; an exception it throws is noted and then carries on outwards
    private static async Task<T> Run<T>(IEffect<Passage> watch, object step, Func<Task<T>> run)
    {
        try
        {
            return await run();
        }
        catch (Exception cause)
        {
            await Told(
                watch,
                new Passage(step, Deed.Threw, cause)
            );
            throw;
        }
    }

    // the watch acts outside the watch, so that a watch built on an envelope does not watch itself
    private static async Task Told(IEffect<Passage> watch, Passage passage)
    {
        Current.Value = default;
        await watch.Act(passage);
    }

    private static object Boxed<T>(T value) => value is { } some ? some : string.Empty;

    // a watched stretch of code, which hands the watch back to what was watched before it as it ends
    private sealed class Stretch(Action end) : IDisposable
    {
        public void Dispose() => end();
    }
}
