namespace Eluvion.Extend;

/// <summary>A recording that keeps every passage in the given list, in the order of the run.</summary>
public sealed class ListRecording(IList<Passage> passages) : IRecording
{
    public Task Record(Passage passage)
    {
        passages.Add(passage);
        return Task.CompletedTask;
    }
}
