namespace Eluvion;

/// <summary>Origin of zero or more values.</summary>
/// <remarks>
/// Name it after what it spawns: <c>OverdueOrders</c>. The rest of the chain runs once for each value. An empty flow is a
/// normal outcome, and a later step reacts to it. Pass the token on to whatever it waits for. <c>Spread</c>,
/// <c>Drained</c>, <c>FirstSpawned</c> and <c>LastSpawned</c> convert between one value and many. The design rules
/// compare it with the other kinds of step: <see
/// href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds"> A step is one
/// of five kinds</see>.
/// </remarks>
public interface IFlow<TSpawned>
{
    /// <summary>Values this flow spawns.</summary>
    IAsyncEnumerable<TSpawned> Yield(CancellationToken cancel = default);

    /// <summary>This flow with the given trigger fired after every spawned value.</summary>
    IFlow<TSpawned> Trigger(ITrigger trigger);

    /// <summary>This flow with the given effect applied to every spawned value.</summary>
    IFlow<TSpawned> Effect(IEffect<TSpawned> effect);

    /// <summary>This flow with every spawned value transformed by the given craft.</summary>
    IFlow<TNewSpawn> Craft<TNewSpawn>(ICraft<TSpawned, TNewSpawn> craft);

    /// <summary>The given part of a chain, opened on this flow, with its steps extended the way this flow extends its own.</summary>
    TOpened Opened<TOpened>(IOpening<IFlow<TSpawned>, TOpened> opening);
}
