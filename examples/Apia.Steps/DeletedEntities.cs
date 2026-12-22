using Apia.Memory.Branch;
using Eluvion.Effect;

namespace Apia.Steps;

/// <summary>Each entity that the value names by its id, staged as deleted in the branch.</summary>
public sealed class DeletedEntities<TValue, TEntity>(IBranch branch, Func<TValue, IAsyncEnumerable<Guid>> valueAsIds) : EffectEnvelope<TValue>(async value =>
{
    await foreach (var id in valueAsIds(value))
        await branch.Delete<TEntity>(id);
});
