namespace Eluvion;

/// <summary>Origin of a chain, with exactly one value.</summary>
/// <remarks>
/// Name it after what it holds or where that came from: <c>OrderFromRepo</c>. Building a seed runs nothing, and the
/// work only starts at <see cref="Yield"/>. Pass the token on to whatever it waits for. Use an <see cref="IFlow{T}"/>
/// for zero or more values. The design rules compare it with the other kinds of step: <see
/// href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds"> A step is
/// one of five kinds</see>. A use case has one chain, which starts with the seed of its wish, as <see
/// href="https://github.com/Meerownymous/Eluvion/blob/main/docs/usecase-design.md#a-use-case-holds-one-chain">
/// Designing a use case</see> shows.
/// </remarks>
public interface ISeed<TSpawned>
{
    /// <summary>Value of this seed.</summary>
    Task<TSpawned> Yield(CancellationToken cancel = default);

    /// <summary>This seed, followed by the given trigger.</summary>
    ISeed<TSpawned> Trigger(ITrigger trigger);

    /// <summary>This seed, followed by the given effect on its value.</summary>
    ISeed<TSpawned> Effect(IEffect<TSpawned> effect);

    /// <summary>This seed, with its value transformed by the given craft.</summary>
    ISeed<TNewSpawn> Craft<TNewSpawn>(ICraft<TSpawned, TNewSpawn> craft);

    /// <summary>The given part of a chain, opened on this seed, with its steps extended the way this seed extends its own.</summary>
    TOpened Opened<TOpened>(IOpening<ISeed<TSpawned>, TOpened> opening);
}
