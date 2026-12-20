using Eluvion.Craft;
using Eluvion.Effect;

namespace Eluvion.Trigger;

/// <summary>A trigger built from the given async action.</summary>
public sealed class AsTrigger(Func<Task> deed) : ITrigger
{
    /// <summary>A trigger built from the given synchronous action.</summary>
    public AsTrigger(Action deed) : this(() =>
    {
        deed();
        return Task.CompletedTask;
    })
    { }
    public async Task Fire() => await deed();

    public ITrigger Trigger(ITrigger trigger) => new TriggerLink(this, trigger);

    public IEffect<TIn> Effect<TIn>(IEffect<TIn> effect) =>
        new EffectLink<TIn>(
            new AsEffect<TIn>(_ => Fire()),
            effect
        );

    public ICraft<TIn, TOut> Craft<TIn, TOut>(ICraft<TIn, TOut> craft) =>
        new Triggered<TIn, TOut>(this, craft);
}

public static partial class TriggerSmarts
{
    /// <summary>A trigger firing this action.</summary>
    public static ITrigger AsTrigger(this Action deed) => new AsTrigger(deed);

    /// <summary>A trigger firing this async action.</summary>
    public static ITrigger AsTrigger(this Func<Task> deed) => new AsTrigger(deed);
}
