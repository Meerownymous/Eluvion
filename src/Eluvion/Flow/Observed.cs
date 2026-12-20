using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace Eluvion.Flow;

/// <summary>
/// A flow spawning every value an observable emits. The subscription is released
/// when the observable completes, when the token is cancelled, or when the
/// consumer stops enumerating.
/// </summary>
public sealed class Observed<T>(IObservable<T> source) : FlowEnvelope<T>(ct => Emitted(source, ct))
{
    private static async IAsyncEnumerable<T> Emitted(
        IObservable<T> source, [EnumeratorCancellation] CancellationToken ct
    )
    {
        var channel = Channel.CreateUnbounded<T>();
        using var subscription = source.Subscribe(
            new ChannelObserver(channel.Writer)
        );

        await foreach (var spawned in channel.Reader.ReadAllAsync(ct))
            yield return spawned;
    }

    /// <summary>An observer that hands every value on to a channel.</summary>
    private sealed class ChannelObserver(ChannelWriter<T> writer) : IObserver<T>
    {
        public void OnNext(T value) => writer.TryWrite(value);
        public void OnCompleted() => writer.Complete();
        public void OnError(Exception error) => writer.Complete(error);
    }
}

public static partial class FlowSmarts
{
    /// <summary>A flow spawning everything this observable emits.</summary>
    public static IFlow<T> AsFlow<T>(this IObservable<T> source) => new Observed<T>(source);
}
