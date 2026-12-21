using Apia;
using Apia.Memory;
using Apia.Memory.Store;
using Eluvion.Seed;
using OneOf;

namespace Apia.Steps;

/// <summary>The entity under the id as the recall holds it.</summary>
public sealed class RecalledEntity<T>(IRecall recall, Guid id) : SeedEnvelope<OneOf<T, NotFound>>(() =>
    recall.Entities<T>()
        .Entity(id)
);
