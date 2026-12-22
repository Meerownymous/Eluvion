using Apia.Identity;
using Apia.Memory;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Memory.Scope;
using OneOf;

namespace Apia.StandIn;

/// <summary>A branch of a stand-in memory whose commit always succeeds, its changes within every one of the given scopes.</summary>
public sealed class StandInBranch(
    Dictionary<(Type, Guid), object> kept,
    IIdentity<object> identity,
    IReadOnlyList<IScopes> scopes
) : IBranch
{
    private readonly List<((Type, Guid) Key, OneOf<object, None> Entity)> staged = new();

    public IRecall Recall() => new StandInRecall(Overlaid, scopes);

    public Task Save<T>(T entity)
    {
        var id = Id(entity);
        if (
            !Permitted(
                KeptUnder<T>(id)
                    .Append(entity),
                (scope, saved) => scope.CanWrite(saved)
            )
        )
            throw new UnauthorizedAccessException(
                $"Cannot save {typeof(T).Name}: the scopes in force do not permit writing it."
            );
        staged.Add(
            ((typeof(T), id), Present(entity))
        );
        return Task.CompletedTask;
    }

    public Task Delete<T>(Guid id)
    {
        if (
            !Permitted(
                KeptUnder<T>(id),
                (scope, removed) => scope.CanDelete(removed)
            )
        )
            throw new UnauthorizedAccessException(
                $"Cannot delete {typeof(T).Name} {id}: the scopes in force do not permit removing it."
            );
        staged.Add(
            ((typeof(T), id), new None(typeof(T)))
        );
        return Task.CompletedTask;
    }

    public Guid Id<T>(T entity) =>
        identity.Of(
            Present(entity)
        );

    public Task<OneOf<Committed, Stale>> Commit()
    {
        Written(kept, staged);
        return Task.FromResult<OneOf<Committed, Stale>>(
            new Committed(
                staged.Select(change => new Changed(change.Key.Item1, change.Key.Item2))
                    .ToList()
            )
        );
    }

    /// <summary>What is kept, with the staged changes over it.</summary>
    private IReadOnlyDictionary<(Type, Guid), object> Overlaid() =>
        Written(
            new Dictionary<(Type, Guid), object>(kept),
            staged
        );

    /// <summary>The entity kept under the id, as this branch shows it, or none.</summary>
    private IEnumerable<T> KeptUnder<T>(Guid id) =>
        Overlaid()
            .Where(entry => entry.Key == (typeof(T), id))
            .Select(entry => entry.Value)
            .OfType<T>();

    /// <summary>Whether every scope covers the entities and lets the rule hold for each of them.</summary>
    private bool Permitted<T>(IEnumerable<T> entities, Func<IScope<T>, T, bool> permits) =>
        scopes.All(given =>
            given.Scope<T>()
                .Match(scope => entities.All(entity => permits(scope, entity)), _ => false)
        );

    /// <summary>The given entries, once the changes are written into them.</summary>
    private static Dictionary<(Type, Guid), object> Written(
        Dictionary<(Type, Guid), object> entries,
        IReadOnlyList<((Type, Guid) Key, OneOf<object, None> Entity)> changes
    )
    {
        foreach (var change in changes)
            change.Entity.Switch(
                entity => entries[change.Key] = entity,
                _ => entries.Remove(change.Key)
            );
        return entries;
    }

    /// <summary>The entity, which a branch of Apia never saves as nothing.</summary>
    private static object Present<T>(T entity) =>
        // Apia's IBranch hands Save and Id an entity of an open T, which the compiler holds possibly null.
#pragma warning disable STRICT1016
        entity == null ? throw new ArgumentNullException(nameof(entity)) : entity;
#pragma warning restore STRICT1016
}
