using Tonga.Enumerable;

namespace Eluvion.Tests.Examples;

/// <summary>Sequence that throws the given failure as soon as somebody asks for its first value.</summary>
public sealed class BrokenSequence<T>(Exception failure) : EnumerableEnvelope<T>(
    new[] { failure }
        .Select<Exception, T>(thrown => throw thrown)
);
