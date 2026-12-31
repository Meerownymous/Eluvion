namespace Eluvion.Tests.Flow;

/// <summary>Async sequence made of a synchronous one.</summary>
public sealed class AsAsyncEnumerable<T>(IEnumerable<T> origin) : IAsyncEnumerable<T>
{
    public async IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancel = default)
    {
        foreach (var item in origin)
        {
            await Task.Yield();
            cancel.ThrowIfCancellationRequested();
            yield return item;
        }
    }
}
