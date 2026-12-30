using Apia.Memory.Branch;
using Eluvion.Effect;

namespace Apia.Steps;

/// <summary>Effect that stages the entity in the branch, to be written by its commit.</summary>
public sealed class InBranch<T>(IBranch branch) : EffectEnvelope<T>(entity =>
    branch.Save(entity)
);
