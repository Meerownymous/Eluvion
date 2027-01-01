namespace Eluvion.Watch;

/// <summary>Recording that keeps no passages.</summary>
public sealed class NoRecording() : RecordingEnvelope(_ => Task.CompletedTask);
