namespace Eluvion.Flow;

/// <summary>A flow over the given async sequence.</summary>
public sealed class AsFlow<T>(Func<CancellationToken, IAsyncEnumerable<T>> tokenAsValues) : FlowEnvelope<T>(tokenAsValues)
{
    /// <summary>A flow spawning the values of the given async sequence.</summary>
    public AsFlow(IAsyncEnumerable<T> source) : this(_ => source)
    { }

    /// <summary>A flow spawning everything the given observable emits.</summary>
    public AsFlow(IObservable<T> source) : this(new Observed<T>(source).Yield)
    { }
}

public static partial class FlowSmarts
{
    /// <summary>A flow spawning the values of this async sequence.</summary>
    public static IFlow<T> AsFlow<T>(this IAsyncEnumerable<T> source) => new AsFlow<T>(source);

    /// <summary>A flow spawning everything this observable emits.</summary>
    public static IFlow<T> AsFlow<T>(this IObservable<T> source) => new AsFlow<T>(source);
}
