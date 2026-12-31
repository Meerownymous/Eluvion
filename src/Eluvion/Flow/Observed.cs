using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace Eluvion.Flow;

/// <summary>Flow that spawns every value an observable emits and stays subscribed for as long as it is enumerated.</summary>
public sealed class Observed<T>(IObservable<T> source) : FlowEnvelope<T>(cancel => Emitted(source, cancel))
{
    private static async IAsyncEnumerable<T> Emitted(
        IObservable<T> source, [EnumeratorCancellation] CancellationToken cancel
    )
    {
        var channel = Channel.CreateUnbounded<T>();
        using var subscription = source.Subscribe(new ChannelObserver(channel.Writer));

        await foreach (var spawned in channel.Reader.ReadAllAsync(cancel))
            yield return spawned;
    }

    /// <summary>Observer that writes every value to a channel.</summary>
    private sealed class ChannelObserver(ChannelWriter<T> writer) : IObserver<T>
    {
        public void OnNext(T value) => writer.TryWrite(value);
        public void OnCompleted() => writer.Complete();
        public void OnError(Exception error) => writer.Complete(error);
    }
}
