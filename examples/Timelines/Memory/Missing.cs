using Apia.Memory.Store;
using Eluvion.Fact;
using OneOf;

namespace Timelines.Memory;

/// <summary>That an id holds no entity.</summary>
public sealed class Missing<T>() : FactEnvelope<OneOf<T, NotFound>>(
    found => found.Match(_ => false, _ => true),
    nameof(Missing<T>)
);
