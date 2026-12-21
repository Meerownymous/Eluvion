using System.Linq.Expressions;
using Apia.Memory.Scope;
using OneOf;

namespace Apia.StandIn;

/// <summary>Scopes that cover one entity, whose entities may be read, saved and removed where they meet the statement.</summary>
public sealed class EntityScopes<TEntity>(Expression<Func<TEntity, bool>> statement) : IScopes
{
    private readonly IScope<TEntity> scope = new GivenScope(statement);

    public OneOf<IScope<T>, None> Scope<T>() =>
        new[] { scope }
            .OfType<IScope<T>>()
            .Select(OneOf<IScope<T>, None>.FromT0)
            .DefaultIfEmpty(
                new None(typeof(T))
            ).First();

    /// <summary>The scope of one entity, which lets an entity be read, saved and removed where it meets the statement.</summary>
    private sealed class GivenScope(Expression<Func<TEntity, bool>> statement) : IScope<TEntity>
    {
        // Interpreted: compiling costs more than testing the few entities a scope lives for.
        private readonly Lazy<Func<TEntity, bool>> holds = new(() => statement.Compile(preferInterpretation: true));

        public bool CanRead(TEntity entity) => holds.Value(entity);

        public bool CanWrite(TEntity entity) => holds.Value(entity);

        public bool CanDelete(TEntity entity) => holds.Value(entity);

        public OneOf<Expression<Func<TEntity, bool>>, None> Condition() => statement;
    }
}
