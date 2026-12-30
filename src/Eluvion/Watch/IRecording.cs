namespace Eluvion.Watch;

/// <summary>Record of the passages of a run, wherever it keeps them.</summary>
public interface IRecording
{
    /// <summary>Keeps the given passage of the run.</summary>
    Task Record(Passage passage);
}
