using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The chain of the named use case, read from the given source with the docs it holds.</summary>
public sealed class ReadChain(string useCase, string source) : SeedEnvelope<Chain>(
    new AsSeed<Chain>(() =>
        new UseCaseChainMap(
            new ParsedSources([source]),
            new ClassDocMap(
                new ParsedSources([source])
            )
        )[useCase]
    )
);
