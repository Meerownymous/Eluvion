using Apia.Memory.Branch;
using Apia.Query;
using Eluvion.Effect;

namespace Apia.Steps;

/// <summary>Each TGone staged as deleted in the branch, by the id read off what the query for the value finds.</summary>
public sealed class QueriedGone<TValue, TFound, TGone>(
    IBranch branch,
    Func<TValue, IAggregateQuery<TFound>> valueAsQuery,
    Func<TFound, Guid> foundAsId
) : EffectEnvelope<TValue>(async value =>
{
    await foreach (var found in
        branch.Aggregate(
            valueAsQuery(value)
        )
    )
        await branch.Delete<TGone>(
            foundAsId(found)
        );
});
