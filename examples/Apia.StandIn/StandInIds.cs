namespace Apia.StandIn;

/// <summary>
/// The ids entities are kept under, each of its own entity: an entity takes the id of the first entry made for its
/// kind, and one of a kind no entry is made for throws InvalidOperationException.
/// </summary>
public sealed class StandInIds(IReadOnlyList<Func<object, IEnumerable<Guid>>> ids)
{
    /// <summary>Ids for no entity yet.</summary>
    public StandInIds() : this([]) { }

    /// <summary>These ids, and the given one for every entity of the given kind.</summary>
    public StandInIds With<TEntity>(Func<TEntity, Guid> id) =>
        new(
            [
                .. ids,
                entity =>
                    new[] { entity }
                        .OfType<TEntity>()
                        .Select(id)
            ]
        );

    /// <summary>The id the given entity is kept under.</summary>
    public Guid Of(object entity) =>
        ids
            .SelectMany(id => id(entity))
            .ToList() is [var found, ..]
                ? found
                : throw new InvalidOperationException($"No identity for {entity}.");
}
