using Eluvion.Misc;

namespace Eluvion.Seed;

/// <summary>Seed with a value deserialized from the given JSON text.</summary>
public sealed class FromJson<TSeed>(TextMorph json) : SeedEnvelope<TSeed>(
    new AsSeed<TSeed>(() =>
        Task.FromResult(
            new Deserialized<TSeed>(json)
                .Value()
        )
    )
) where TSeed : notnull;