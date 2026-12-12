namespace Eluvion.Watch;

/// <summary>What a step did in a watched run.</summary>
public enum Deed
{
    /// <summary>A craft took the value it then crafted from.</summary>
    Took,
    /// <summary>A seed or a craft handed out its value.</summary>
    Yielded,
    /// <summary>An effect acted on the value.</summary>
    Acted,
    /// <summary>A trigger fired.</summary>
    Fired,
    /// <summary>A flow spawned one of its values.</summary>
    Spawned,
    /// <summary>A step threw, and the exception carries on outwards.</summary>
    Threw
}
