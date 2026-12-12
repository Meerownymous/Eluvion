using System.Linq.Expressions;
using Apia.Memory;
using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Memory.Entities;
using Apia.Memory.Store;
using Apia.Query;
using OneOf;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Timelines;

namespace Timelines.Tests.StandIn;

/// <summary>
/// A memory for the tests, kept in the process: no backend of Apia's, only enough of its behaviour for a use case to
/// read, stage and commit. Its commits always succeed; <see cref="StaleBranches"/> answers Stale instead.
/// </summary>
public sealed class StandInMemory : IMemory
{
    private readonly Kept kept = new();

    public IRecall Recall() => new StandInRecall(() => kept.Entries());

    public IBranches Branches() => new StandInBranches(kept);

    /// <summary>The memory with the given entities committed.</summary>
    public async Task<StandInMemory> With<T>(params T[] entities)
    {
        var branch = Branches().Branch();
        foreach (var entity in entities)
            await branch.Save(entity);
        await branch.Commit();
        return this;
    }
}

/// <summary>Every entity committed so far, by its type and id.</summary>
public sealed class Kept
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

    /// <summary>The id the entity is kept under, as the Timelines blueprint names it.</summary>
    public static Guid IdOf(object entity) =>
        entity switch
        {
            Timeline timeline => new TimelineIdentity().Of(timeline),
            Post post => new PostIdentity().Of(post),
            Tag tag => new TagIdentity().Of(tag),
            AsBlob<Photo> photo => new PhotoIdentity().Of(photo.Details()),
            _ => throw new InvalidOperationException($"No identity for {entity.GetType().Name}.")
        };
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
            Task.FromResult<OneOf<Committed, Stale>>(new Stale([new Changed(typeof(object), Guid.Empty)]));
    }
}

public sealed class StandInBranch(Kept kept) : IBranch
{
    private readonly List<((Type, Guid) key, object? entity)> staged = new();

    public IRecall Recall() => new StandInRecall(Overlaid);

    public Task Save<T>(T entity)
    {
        var some = (object)entity!;
        staged.Add(((typeof(T), Kept.IdOf(some)), some));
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
            new Committed(staged.Select(change => new Changed(change.key.Item1, change.key.Item2)).ToList())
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
            entries().TryGetValue((typeof(T), id), out var entity)
                ? OneOf<T, NotFound>.FromT0((T)entity)
                : OneOf<T, NotFound>.FromT1(new NotFound(id))
        );

    public IAsyncEnumerable<T> All() => Matching();

    public IAsyncEnumerable<T> Matching(params Expression<Func<T, bool>>[] conditions)
    {
        var compiled = conditions.Select(condition => condition.Compile()).ToList();
        return entries()
            .Where(entry => entry.Key.Item1 == typeof(T))
            .OrderBy(entry => entry.Key.Item2.ToString("N"))
            .Select(entry => (T)entry.Value)
            .Where(entity => compiled.All(holds => holds(entity)))
            .ToList()
            .ToAsyncEnumerable();
    }
}
