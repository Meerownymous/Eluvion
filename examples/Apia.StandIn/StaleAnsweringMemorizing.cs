using Apia.Memory;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using OneOf;

namespace Apia.StandIn;

/// <summary>The given memorizing, whose branches answer every commit with Stale and write nothing.</summary>
public sealed class StaleAnsweringMemorizing(IMemorizing inner) : IMemorizing
{
    public IBranch NewBranch() => new StaleAnsweringBranch(inner.NewBranch());

    /// <summary>The given branch, which answers its commit with Stale and writes nothing.</summary>
    private sealed class StaleAnsweringBranch(IBranch inner) : IBranch
    {
        public IRecall Recall() => inner.Recall();

        public Task Save<T>(T entity) => inner.Save(entity);

        public Task Delete<T>(Guid id) => inner.Delete<T>(id);

        public Guid Id<T>(T entity) => inner.Id(entity);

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
