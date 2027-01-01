namespace Eluvion.Watch;

/// <summary>Recording that keeps every passage in the given list, in the order of the run.</summary>
public sealed class ListRecording(IList<Passage> passages) : RecordingEnvelope(passage =>
{
    passages.Add(passage);
    return Task.CompletedTask;
});
