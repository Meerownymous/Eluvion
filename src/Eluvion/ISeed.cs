namespace Eluvion;

/// <summary>The origin of a chain, holding exactly one value.</summary>
/// <remarks>
/// Name it for what it holds or where it came from: <c>OrderFromRepo</c>. Building a seed runs nothing, and the work
/// starts at <see cref="Yield"/>. Take an <see cref="IFlow{T}"/> for nought to many values.
/// The design rules set it beside the other kinds of step:
/// <see href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds">
/// A step is one of five kinds</see>.
/// A use case holds one chain, started by the seed of its wish, as
/// <see href="https://github.com/Meerownymous/Eluvion/blob/main/docs/usecase-design.md#a-use-case-holds-one-chain">
/// Designing a use case</see> shows.
/// </remarks>
public interface ISeed<TSpawned>
{
    /// <summary>The value this seed holds.</summary>
    Task<TSpawned> Yield();

    /// <summary>This seed with the given trigger appended to fire after yielding.</summary>
    ISeed<TSpawned> Trigger(ITrigger trigger);

    /// <summary>This seed with the given effect applied to its value after yielding.</summary>
    ISeed<TSpawned> Effect(IEffect<TSpawned> effect);

    /// <summary>This seed with its yielded value transformed through the given craft.</summary>
    ISeed<TNewSpawn> Craft<TNewSpawn>(ICraft<TSpawned, TNewSpawn> craft);

    /// <summary>The given part of a chain opened on this seed, its steps extended as this seed extends its own.</summary>
    TOpened Opened<TOpened>(IOpening<ISeed<TSpawned>, TOpened> opening);
}
