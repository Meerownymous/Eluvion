using Eluvion.Watch;

namespace Eluvion;

/// <summary>A part of a chain opened on a seed or a section, built watched where the chain it opens on is watched.</summary>
public interface IOpening<in TOrigin, out TOpened>
{
    /// <summary>This part opened on the given origin, which no recording watches.</summary>
    TOpened Plain(TOrigin origin);

    /// <summary>This part opened on the origin, each of its steps watched by the given recording.</summary>
    TOpened Watched(TOrigin origin, IRecording recording);
}
