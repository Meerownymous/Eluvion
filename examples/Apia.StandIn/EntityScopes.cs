using Apia.Memory.Scope;
using OneOf;

namespace Apia.StandIn;

/// <summary>Scopes that cover one entity, whose entities may be read, saved and removed where they are in scope.</summary>
public sealed class EntityScopes<TEntity>(Func<TEntity, bool> inScope) : IScopes
{
    public OneOf<IScope<T>, None> Scope<T>() =>
        new[] { new GivenScope(inScope) }
            .OfType<IScope<T>>()
            .Select(OneOf<IScope<T>, None>.FromT0)
            .DefaultIfEmpty(
                new None(typeof(T))
            ).First();

    /// <summary>The scope of one entity, which lets an entity be read, saved and removed where it is in scope.</summary>
    private sealed class GivenScope(Func<TEntity, bool> inScope) : IScope<TEntity>
    {
        public bool CanRead(TEntity entity) => inScope(entity);

        public bool CanWrite(TEntity entity) => inScope(entity);

        public bool CanDelete(TEntity entity) => inScope(entity);
    }
}
