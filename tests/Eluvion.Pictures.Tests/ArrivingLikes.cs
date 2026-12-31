namespace Eluvion.Pictures.Tests;

/// <summary>Async sequence of two likes, from a class whose name doesn't say what its items are.</summary>
public sealed class ArrivingLikes : IAsyncEnumerable<Like>
{
    public async IAsyncEnumerator<Like> GetAsyncEnumerator(CancellationToken cancel = default)
    {
        await Task.Yield();
        yield return new Like(1);
        yield return new Like(2);
    }
}
