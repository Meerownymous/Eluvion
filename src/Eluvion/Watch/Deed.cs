namespace Eluvion.Watch;

/// <summary>What a step did in a recorded run.</summary>
public enum Deed
{
    /// <summary>A craft took its input.</summary>
    Took,
    /// <summary>A craft or a use case yielded its value.</summary>
    Yielded,
    /// <summary>An effect acted on the value.</summary>
    Acted,
    /// <summary>A trigger fired.</summary>
    Fired,
    /// <summary>A flow spawned one of its values.</summary>
    Spawned,
    /// <summary>A step threw, and the exception goes on to the caller.</summary>
    Threw
}
