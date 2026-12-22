namespace Eluvion;

/// <summary>An origin of nought to many values.</summary>
/// <remarks>
/// Name it for what it spawns: <c>OverdueOrders</c>. The rest of the chain runs once for each value. An empty flow is
/// a normal outcome, and a later step reacts to it. <c>Spread</c>, <c>Drained</c>, <c>FirstOf</c> and <c>LastOf</c>
/// lead between one value and many.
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
