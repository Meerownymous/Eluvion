using System.Runtime.CompilerServices;
using Eluvion.Craft;
using Eluvion.Effect;

namespace Eluvion.Trigger;

/// <summary>Trigger made of a cancellable async action.</summary>
[method: OverloadResolutionPriority(1)]
public sealed class AsTrigger(Func<CancellationToken, Task> act) : ITrigger
{
    /// <summary>Trigger made of an async action.</summary>
    public AsTrigger(Func<Task> act) : this(_ => act())
    { }

    /// <summary>Trigger made of a synchronous action.</summary>
    public AsTrigger(Action act) : this(() =>
    {
        act();
        return Task.CompletedTask;
    })
    { }

    public async Task Fire(CancellationToken cancel = default)
    {
        cancel.ThrowIfCancellationRequested();
        await act(cancel);
    }

    public ITrigger Trigger(ITrigger trigger) => new TriggerLink(this, trigger);

    public IEffect<TIn> Effect<TIn>(IEffect<TIn> effect) =>
        new EffectLink<TIn>(new AsEffect<TIn>(this), effect);

    public ICraft<TIn, TOut> Craft<TIn, TOut>(ICraft<TIn, TOut> craft) =>
        new Triggered<TIn, TOut>(this, craft);
}

public static partial class TriggerSmarts
{
    /// <summary>Trigger made of this action.</summary>
    public static ITrigger AsTrigger(this Action act) => new AsTrigger(act);

    /// <summary>Trigger made of this async action.</summary>
    public static ITrigger AsTrigger(this Func<Task> act) => new AsTrigger(act);

    /// <summary>Trigger made of this cancellable async action.</summary>
    public static ITrigger AsTrigger(this Func<CancellationToken, Task> act) => new AsTrigger(act);
}
