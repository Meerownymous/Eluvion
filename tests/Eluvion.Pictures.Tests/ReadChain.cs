using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;

namespace Eluvion.Pictures.Tests;

/// <summary>Chain of a use case, read from the given sources together with their docs.</summary>
public sealed class ReadChain(string useCase, IEnumerable<SyntaxTree> sources) : SeedEnvelope<Chain>(
    new AsSeed<Chain>(() =>
        new UseCaseChains(
            new SourceCompilation("App", sources)
                .Value()
        )[useCase]
    )
)
{
    /// <summary>Chain of a use case, read from the given source together with its docs.</summary>
    public ReadChain(string useCase, string source) : this(
        useCase,
        new ParsedSources([source])
    )
    { }
}
