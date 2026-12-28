using System.Linq.Expressions;
using Apia.Memory.Entities;
using Apia.Memory.Scope;
using Apia.Memory.Store;
using OneOf;

namespace Apia.StandIn;

/// <summary>The entities of a stand-in memory that every one of the given scopes lets be read.</summary>
public sealed class StandInEntities<T>(
    Func<IReadOnlyDictionary<(Type, Guid), object>> entries,
    IReadOnlyList<IScopes> scopes
) : EntitiesEnvelope<T>(
    id =>
        Task.FromResult(
            Readable(
                entries()
                    .Where(entry => entry.Key == (typeof(T), id))
                    .Select(entry => entry.Value),
                scopes
            ).Select(OneOf<T, NotFound>.FromT0)
                .DefaultIfEmpty(new NotFound(id))
                .First()
        ),
    () => ReadableMatchesById(entries, scopes, []),
    conditions => ReadableMatchesById(entries, scopes, conditions)
)
{
    private static IAsyncEnumerable<T> ReadableMatchesById(
        Func<IReadOnlyDictionary<(Type, Guid), object>> entries,
        IReadOnlyList<IScopes> scopes,
        Expression<Func<T, bool>>[] conditions
    ) =>
        Readable(
            entries()
                .Where(entry => entry.Key.Item1 == typeof(T))
                .OrderBy(entry => entry.Key.Item2.ToString("N"))
                .Select(entry => entry.Value),
            scopes
        ).Where(entity =>
            conditions.All(condition =>
                condition.Compile()
                    .Invoke(entity)
            )
        ).ToList()
            .ToAsyncEnumerable();

    private static IEnumerable<T> Readable(IEnumerable<object> values, IReadOnlyList<IScopes> scopes) =>
        values.OfType<T>()
            .Where(entity =>
                scopes.All(given =>
                    given.Scope<T>()
                        .Match(scope => scope.CanRead(entity), none => true)
                )
            );
}
