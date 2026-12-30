using Apia.Memory.Branch;
using Eluvion.Effect;

namespace Apia.Steps;

/// <summary>Effect that stages the deletion of each entity whose id the value names.</summary>
public sealed class DeletedEntities<TValue, TEntity>(IBranch branch, Func<TValue, IAsyncEnumerable<Guid>> valueAsIds) : EffectEnvelope<TValue>(async value =>
{
    await foreach (var id in valueAsIds(value))
        await branch.Delete<TEntity>(id);
});
