namespace Eluvion;

/// <summary>
/// The origin of a chain, holding exactly one value. Building a seed runs nothing;
/// the work starts at <see cref="Yield"/>.
/// </summary>
/// <remarks>
/// Name an implementation after what it holds or where it came from — <c>OrderFromRepo</c>,
/// <c>SeedFromJson</c> — never after an activity. A class implements exactly one of
/// <see cref="ISeed{T}"/>, <see cref="ICraft{TIn,TOut}"/>, <see cref="IEffect{T}"/>,
/// <see cref="ITrigger"/>, <see cref="IFlow{T}"/> and <see cref="IReversible{TOrigin,T}"/>.
/// For 0..n values use <see cref="IFlow{T}"/>; for 0..1 use Tonga's <c>IOptional</c> —
/// never <c>null</c>.
/// Design rules: https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md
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
}