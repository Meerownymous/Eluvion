using Apia.Memory.Store;
using Eluvion.Fact;
using OneOf;

namespace Apia.Steps;

/// <summary>Whether an id has no entity.</summary>
public sealed class Missing<T>() : FactEnvelope<OneOf<T, NotFound>>(found => found.Match(_ => false, notFound => true), nameof(Missing<T>));
