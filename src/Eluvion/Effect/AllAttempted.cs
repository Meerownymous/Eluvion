namespace Eluvion.Effect;

/// <summary>Effect that acts on every value with the given one, even if some fail, and then throws all failures.</summary>
public sealed class AllAttempted<T>(IEffect<T> effect)
    : EffectEnvelope<IEnumerable<T>>((values, cancel) => ActOnAll(effect, values, cancel))
{
    private static async Task ActOnAll(IEffect<T> effect, IEnumerable<T> values, CancellationToken cancel)
    {
        var failures = new List<Exception>();
        foreach (var value in values.TakeWhile(_ => cancel.IsCancellationRequested is false))
            try
            {
                await effect.Act(value, cancel);
            }
            catch (OperationCanceledException) when (cancel.IsCancellationRequested)
            {
            }
            catch (Exception failure)
            {
                failures.Add(failure);
            }
        if (failures.Count > 0)
            throw new AggregateException(failures);
        cancel.ThrowIfCancellationRequested();
    }
}
