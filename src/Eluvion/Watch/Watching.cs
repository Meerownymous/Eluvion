namespace Eluvion.Watch;

/// <summary>The watch of the run in progress, to which the envelopes hand their passages.</summary>
/// <remarks>
/// It is the one state that no constructor hands over: see
/// <c>docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md</c>.
/// </remarks>
public static class Watching
{
    private static readonly AsyncLocal<IEffect<Passage>?> Current = new();

    /// <summary>What a run gives, while every envelope in it hands its passages to the given watch.</summary>
    public static async Task<T> During<T>(IEffect<Passage> watch, Func<Task<T>> run)
    {
        Current.Value = watch;
        return await run();
    }

    /// <summary>A watched stretch of code from here on, until it is disposed.</summary>
    public static IDisposable Over(IEffect<Passage> watch)
    {
        var before = Current.Value;
        Current.Value = watch;
        return new Stretch(() => Current.Value = before);
    }

    /// <summary>The value a step yields, noted as yielded.</summary>
    public static Task<T> Yielded<T>(object step, Func<Task<T>> yield) =>
        Current.Value is { } watch ? Noted(watch, step, yield) : yield();

    /// <summary>The value a craft makes, with its input noted as taken and its output as yielded.</summary>
    public static Task<TOut> Crafted<TIn, TOut>(object step, TIn ipt, Func<Task<TOut>> craft) =>
        Current.Value is { } watch ? Taken(watch, step, ipt, craft) : craft();

    /// <summary>The act of a step, noted with the value it acted on.</summary>
    public static Task Acted<T>(object step, T ipt, Func<Task> act) =>
        Current.Value is { } watch ? Done(watch, step, Deed.Acted, ipt, act) : act();

    /// <summary>The firing of a step, noted as it is done.</summary>
    public static Task Fired(object step, Func<Task> fire) =>
        Current.Value is { } watch ? Done(watch, step, Deed.Fired, string.Empty, fire) : fire();

    /// <summary>The values a step spawns, each noted as it is handed on.</summary>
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
    // STRICT1003: a using ends the stretch, so it is an IDisposable alone
#pragma warning disable STRICT1003
    private sealed class Stretch(Action end) : IDisposable
    {
        public void Dispose() => end();
    }
#pragma warning restore STRICT1003
}
