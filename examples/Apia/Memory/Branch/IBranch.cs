using Apia.Memory.Branch.Commit;
using OneOf;

namespace Apia.Memory.Branch;

/// <summary>
/// Unit of work that stages saves and deletes, shows them in its recall and writes them all in one commit.
/// </summary>
public interface IBranch
{
    /// <summary>Stored entities, with the staged changes applied.</summary>
    IRecall Recall();

    /// <summary>Stages the entity under the id its identity gives, replacing any entity with that id.</summary>
    /// <remarks>
    /// Throws InvalidOperationException for an id of all zeroes, an entity without an identity, or a text with a NUL or half
    /// a surrogate pair.
    /// </remarks>
    Task Save<T>(T entity);

    /// <summary>
    /// Stages the removal of the entity with this id, or throws InvalidOperationException if that kind of entity has no
    /// identity.
    /// </summary>
    Task Delete<T>(Guid id);

    /// <summary>Id under which the entity is saved, as its identity gives it.</summary>
    /// <remarks>An id of all zeroes and an entity without an identity throw InvalidOperationException.</remarks>
    Guid Id<T>(T entity);

    /// <summary>
    /// Writes all staged changes together, or writes nothing and returns <see cref="Stale"/> with each changed entity and
    /// answer.
    /// </summary>
    Task<OneOf<Committed, Stale>> Commit();
}
