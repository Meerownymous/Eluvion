namespace Eluvion.Flow;

/// <summary>A flow over the given async sequence.</summary>
public sealed class AsFlow<T>(Func<CancellationToken, IAsyncEnumerable<T>> tokenAsValues) : FlowEnvelope<T>(tokenAsValues)
{
    /// <summary>A flow spawning the values of the given async sequence.</summary>
    public AsFlow(IAsyncEnumerable<T> source) : this(_ => source)
    { }
}

public static partial class FlowSmarts
{
    /// <summary>A flow spawning the values of this async sequence.</summary>
    public static IFlow<T> AsFlow<T>(this IAsyncEnumerable<T> source) => new AsFlow<T>(source);
}
