namespace Eluvion.Effect;

/// <summary>Effect that acts on every value with the given one, even if some fail, and then throws all failures.</summary>
public sealed class AllAttempted<T>(IEffect<T> effect) : EffectEnvelope<IEnumerable<T>>(async (values, cancel) =>
{
    var failures = new List<Exception>();
    await Attempt(
        async () =>
        {
            foreach (var value in values.TakeWhile(_ => cancel.IsCancellationRequested is false))
                await Attempt(() => effect.Act(value, cancel), failures, cancel);
        },
        failures,
        cancel
    );
    if (failures.Count > 0)
        throw new AggregateException(failures);
    cancel.ThrowIfCancellationRequested();
})
{
    private static async Task Attempt(Func<Task> work, List<Exception> failures, CancellationToken cancel)
    {
        try
        {
            await work();
        }
        catch (OperationCanceledException) when (cancel.IsCancellationRequested)
        {
        }
        catch (Exception failure)
        {
            failures.Add(failure);
        }
    }
}
