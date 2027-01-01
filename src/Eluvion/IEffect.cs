namespace Eluvion;

/// <summary>Step that acts on the outside world and passes the value on unchanged.</summary>
/// <remarks>
/// Name it after the state it reaches: <c>InRepo</c>, <c>ReservedStock</c>. A step either writes or transforms, never
/// both. It throws only what the caller can't expect, and refusing is the work of a case. Pass the token on to whatever
/// it waits for. The design rules compare it with the other kinds of step: <see
/// href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds"> A step is
/// one of five kinds</see>.
/// </remarks>
public interface IEffect<TIn>
{
    /// <summary>Acts on the outside world with the given input.</summary>
    Task Act(TIn value, CancellationToken cancel = default);

    /// <summary>This effect, followed by the given trigger.</summary>
    IEffect<TIn> Trigger(ITrigger trigger);

    /// <summary>This effect, followed by the given one on the same input.</summary>
    IEffect<TIn> Effect(IEffect<TIn> effect);

    /// <summary>Craft that applies this effect to its input before the given craft transforms it.</summary>
    ICraft<TIn, TCrafted> Craft<TCrafted>(ICraft<TIn, TCrafted> craft);
}
