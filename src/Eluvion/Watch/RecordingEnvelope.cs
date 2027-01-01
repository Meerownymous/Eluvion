namespace Eluvion.Watch;

/// <summary>Recording that keeps a passage with the given async function.</summary>
public abstract class RecordingEnvelope(Func<Passage, Task> record) : IRecording
{
    public Task Record(Passage passage) => record(passage);
}
