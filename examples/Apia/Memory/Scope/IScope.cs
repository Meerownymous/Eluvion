namespace Apia.Memory.Scope;

/// <summary>The rule which entities are visible, writable and deletable.</summary>
public interface IScope<T>
{
    /// <summary>Whether the given entity may be read; one that may not reads as not found.</summary>
    bool CanRead(T entity);

    /// <summary>Whether the given entity may be saved.</summary>
    bool CanWrite(T entity);

    /// <summary>Whether the given entity may be removed.</summary>
    bool CanDelete(T entity);
}
