namespace Eluvion.Pictures.Tests;

/// <summary>Two likes handed out asynchronously, by a class that names no item.</summary>
public sealed class ArrivingLikes : IAsyncEnumerable<Like>
{
    public async IAsyncEnumerator<Like> GetAsyncEnumerator(CancellationToken ct = default)
    {
        await Task.Yield();
        yield return new Like(1);
        yield return new Like(2);
    }
}
