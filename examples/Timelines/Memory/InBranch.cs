using Apia.Memory.Branch;
using Eluvion.Effect;

namespace Timelines.Memory;

/// <summary>The entity staged as saved in the branch, to be written by its commit.</summary>
public sealed class InBranch<T>(IBranch branch) : EffectEnvelope<T>(entity =>
    branch.Save(entity)
);
