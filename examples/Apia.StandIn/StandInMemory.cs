using System.Linq.Expressions;
using Apia.Memory;
using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Memory.Entities;
using Apia.Memory.Store;
using Apia.Query;
using OneOf;

namespace Apia.StandIn;

/// <summary>
/// A memory for the tests, kept in the process: no backend of Apia's, only enough of its behaviour for a use case to
/// read, stage and commit. Its commits always succeed; <see cref="StaleBranches"/> answers Stale instead. The id an
/// entity is kept under comes from the given function, which plays the blueprint of the example under test.
/// </summary>
public sealed class StandInMemory(Func<object, Guid> idOf) : IMemory
{
    private readonly Kept kept = new(idOf);

    public IRecall Recall() => new StandInRecall(() => kept.Entries());

    public IBranches Branches() => new StandInBranches(kept);
}

/// <summary>Every entity committed so far, by its type and id.</summary>
public sealed class Kept(Func<object, Guid> idOf)
{
    private readonly Dictionary<(Type, Guid), object> entries = new();

    public IReadOnlyDictionary<(Type, Guid), object> Entries() => new Dictionary<(Type, Guid), object>(entries);

    public void Write(IEnumerable<((Type, Guid) key, object? entity)> changes)
    {
        foreach (var (key, entity) in changes)
            if (entity is null)
                entries.Remove(key);
            else
                entries[key] = entity;
    }

    /// <summary>The id the entity is kept under.</summary>
    public Guid IdOf(object entity) => idOf(entity);
}

public sealed class StandInBranches(Kept kept) : IBranches
{
    public IBranch Branch() => new StandInBranch(kept);
}

/// <summary>Branches whose commits all answer Stale and write nothing.</summary>
public sealed class StaleBranches(IBranches origin) : IBranches
{
    public IBranch Branch() => new StaleBranch(origin.Branch());

    private sealed class StaleBranch(IBranch origin) : IBranch
    {
        public IRecall Recall() => origin.Recall();
        public Task Save<T>(T entity) => origin.Save(entity);
        public Task Delete<T>(Guid id) => origin.Delete<T>(id);

        public Task<OneOf<Committed, Stale>> Commit() =>
            Task.FromResult<OneOf<Committed, Stale>>(
                new Stale(
                    [
                        new Changed(typeof(object), Guid.Empty)
                    ]
                )
            );
    }
}

public sealed class StandInBranch(Kept kept) : IBranch
{
    private readonly List<((Type, Guid) key, object? entity)> staged = new();

    public IRecall Recall() => new StandInRecall(Overlaid);

    public Task Save<T>(T entity)
    {
        // an entity to save is there: a branch of Apia never saves nothing
        var some = entity is { } there ? there : throw new ArgumentNullException(nameof(entity));
        staged.Add(
            ((typeof(T), kept.IdOf(some)), some)
        );
        return Task.CompletedTask;
    }

    public Task Delete<T>(Guid id)
    {
        staged.Add(((typeof(T), id), null));
        return Task.CompletedTask;
    }

    public Task<OneOf<Committed, Stale>> Commit()
    {
        kept.Write(staged);
        return Task.FromResult<OneOf<Committed, Stale>>(
            new Committed(
                staged.Select(change => new Changed(change.key.Item1, change.key.Item2))
                    .ToList()
            )
        );
    }

    private IReadOnlyDictionary<(Type, Guid), object> Overlaid()
    {
        var all = new Dictionary<(Type, Guid), object>(kept.Entries());
        foreach (var (key, entity) in staged)
            if (entity is null)
                all.Remove(key);
            else
                all[key] = entity;
        return all;
    }
}

public sealed class StandInRecall(Func<IReadOnlyDictionary<(Type, Guid), object>> entries) : IRecall
{
    public IAsyncEnumerable<T> Aggregate<T>(IAggregateQuery<T> query) => query.Results(this);

    public Task<T> Projection<T>(IProjectionQuery<T> query) => query.Result(this);

    public IEntities<T> Entities<T>() => new StandInEntities<T>(entries);
}

public sealed class StandInEntities<T>(Func<IReadOnlyDictionary<(Type, Guid), object>> entries) : IEntities<T>
{
    public Task<OneOf<T, NotFound>> Entity(Guid id) =>
        Task.FromResult(
            entries()
                .Where(entry => entry.Key == (typeof(T), id))
                .Select(entry => entry.Value)
                .OfType<T>()
                .Select(OneOf<T, NotFound>.FromT0)
                .DefaultIfEmpty(
                    OneOf<T, NotFound>.FromT1(
                        new NotFound(id)
                    )
                )
                .First()
        );

    public IAsyncEnumerable<T> All() => Matching();

    public IAsyncEnumerable<T> Matching(params Expression<Func<T, bool>>[] conditions)
    {
        var compiled = conditions.Select(condition => condition.Compile())
            .ToList();
        return entries()
            .Where(entry => entry.Key.Item1 == typeof(T))
            .OrderBy(entry => entry.Key.Item2.ToString("N"))
            .Select(entry => entry.Value)
            .OfType<T>()
            .Where(entity => compiled.All(holds => holds(entity)))
            .ToList()
            .ToAsyncEnumerable();
    }
}
