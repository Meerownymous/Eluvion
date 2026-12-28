using Apia.Identity;
using Apia.Memory;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Memory.Scope;
using Eluvion.Misc;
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

    public IRecall Recall() => new StandInRecall(WithStagedChanges, scopes);

    public Task Save<T>(T entity)
    {
        var id = Id(entity);
        if (
            !ArePermitted(
                EntityOrNone<T>(id)
                    .Append(entity),
                (scope, saved) => scope.CanWrite(saved)
            )
        )
            throw new UnauthorizedAccessException($"Cannot save {typeof(T).Name}: the scopes in force do not permit writing it.");
        staged.Add(
            (
                (typeof(T), id),
                new NoNull<object>(() => entity)
                    .Value()
            )
        );
        return Task.CompletedTask;
    }

    public Task Delete<T>(Guid id)
    {
        if (
            !ArePermitted(
                EntityOrNone<T>(id),
                (scope, removed) => scope.CanDelete(removed)
            )
        )
            throw new UnauthorizedAccessException($"Cannot delete {typeof(T).Name} {id}: the scopes in force do not permit removing it.");
        staged.Add(((typeof(T), id), new None(typeof(T))));
        return Task.CompletedTask;
    }

    public Guid Id<T>(T entity) =>
        identity.Of(
            new NoNull<object>(() => entity)
                .Value()
        );

    public Task<OneOf<Committed, Stale>> Commit()
    {
        WriteChanges(kept, staged);
        return Task.FromResult<OneOf<Committed, Stale>>(
            new Committed(
                staged.Select(change => new Changed(change.Key.Item1, change.Key.Item2))
                    .ToList()
            )
        );
    }

    private IReadOnlyDictionary<(Type, Guid), object> WithStagedChanges()
    {
        var entries = new Dictionary<(Type, Guid), object>(kept);
        WriteChanges(entries, staged);
        return entries;
    }

    private IEnumerable<T> EntityOrNone<T>(Guid id) =>
        WithStagedChanges()
            .Where(entry => entry.Key == (typeof(T), id))
            .Select(entry => entry.Value)
            .OfType<T>();

    private bool ArePermitted<T>(IEnumerable<T> entities, Func<IScope<T>, T, bool> permits) =>
        scopes.All(given =>
            given.Scope<T>()
                .Match(scope => entities.All(entity => permits(scope, entity)), _ => false)
        );

    private static void WriteChanges(
        Dictionary<(Type, Guid), object> entries,
        IReadOnlyList<((Type, Guid) Key, OneOf<object, None> Entity)> changes
    )
    {
        foreach (var change in changes)
            change.Entity.Switch(entity => entries[change.Key] = entity, _ => entries.Remove(change.Key));
    }
}
