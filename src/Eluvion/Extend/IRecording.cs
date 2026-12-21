namespace Eluvion.Extend;

/// <summary>A record of the passages of a recorded run, kept wherever its form keeps them.</summary>
public interface IRecording
{
    /// <summary>Keeps the given passage of the run.</summary>
    Task Record(Passage passage);
}
