namespace Eluvion.Watch;

/// <summary>Recording that keeps no passages.</summary>
public sealed class NoRecording : IRecording
{
    public Task Record(Passage passage) => Task.CompletedTask;
}
