using System.Linq.Expressions;
using Apia.Memory.Scope;
using OneOf;

namespace Apia.StandIn;

/// <summary>Scopes for one kind of entity, which may be read, saved and removed if it meets the statement.</summary>
public sealed class EntityScopes<TEntity>(Expression<Func<TEntity, bool>> statement) : IScopes
{
    private readonly IScope<TEntity> scope = new GivenScope(statement);

    public OneOf<IScope<T>, None> Scope<T>() =>
#pragma warning disable SNIP1022_ClassQuestion
        scope is IScope<T> own
#pragma warning restore SNIP1022_ClassQuestion
            ? OneOf<IScope<T>, None>.FromT0(own)
            : new None(typeof(T));

    /// <summary>Scope for one kind of entity, which may be read, saved and removed if it meets the statement.</summary>
    private sealed class GivenScope(Expression<Func<TEntity, bool>> statement) : IScope<TEntity>
    {
        private readonly Lazy<Func<TEntity, bool>> holds = new(() => statement.Compile(preferInterpretation: true));

        public bool CanRead(TEntity entity) => holds.Value(entity);

        public bool CanWrite(TEntity entity) => holds.Value(entity);

        public bool CanDelete(TEntity entity) => holds.Value(entity);

        public OneOf<Expression<Func<TEntity, bool>>, None> Condition() => statement;
    }
}
