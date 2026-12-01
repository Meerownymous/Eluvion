namespace Eluvion;

/// <summary>
/// An origin of nought to many values, where the rest of the chain runs once per value.
/// Building a flow runs nothing; the work starts when the sequence is enumerated.
/// </summary>
/// <remarks>
/// Cardinality lives in the type, so crossing between one value and many is a named step —
/// <c>Spread</c>, <c>Drained</c>, <c>FirstOf</c>, <c>LastOf</c> — never an implicit unwrap.
/// Name an implementation after what it spawns. An empty flow is a normal outcome: nothing
/// matched, so nothing runs; a use case that has to react to that reacts in another step,
/// not by asking the flow a question.
/// Design rules: https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md
/// </remarks>
public interface IFlow<TSpawned>
{
    /// <summary>The values this flow spawns.</summary>
    IAsyncEnumerable<TSpawned> Yield(CancellationToken ct = default);

    /// <summary>This flow with the given trigger fired after every spawned value.</summary>
    IFlow<TSpawned> Trigger(ITrigger trigger);

    /// <summary>This flow with the given effect applied to every spawned value.</summary>
    IFlow<TSpawned> Effect(IEffect<TSpawned> effect);

    /// <summary>This flow with every spawned value transformed through the given craft.</summary>
    IFlow<TNewSpawn> Craft<TNewSpawn>(ICraft<TSpawned, TNewSpawn> craft);
}
