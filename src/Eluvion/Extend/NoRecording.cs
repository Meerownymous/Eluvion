namespace Eluvion.Extend;

/// <summary>A recording that keeps no passage, for a run recorded where nobody reads what it did.</summary>
public sealed class NoRecording : IRecording
{
    public Task Record(Passage passage) => Task.CompletedTask;
}
