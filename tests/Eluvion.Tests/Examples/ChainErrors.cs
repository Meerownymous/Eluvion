using Eluvion.Snippers.Chains;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using OneOf;
using Replycate;
using Tonga.Enumerable;

namespace Eluvion.Tests.Examples;

/// <summary>Compiler errors of a use case that builds the given chain on its seed.</summary>
public sealed class ChainErrors(string chain) : EnumerableEnvelope<string>(
    new ReportedDiagnostics(
        new BranchedChainRule(),
        [
            CSharpSyntaxTree.ParseText(
                $$"""
                using Eluvion;
                using Eluvion.Craft;
                using Eluvion.Fact;
                using Eluvion.Seed;
                using Eluvion.UseCase;
                using OneOf;
                using Replycate;
                public sealed class Found() : CraftEnvelope<int, OneOf<int, Conflict>>(number => number);
                public sealed class Kept() : CraftEnvelope<OneOf<int, Conflict>, OneOf<int, Conflict>>(outcome => outcome);
                public sealed class Finding() : UseCaseEnvelope<int, OneOf<int, Conflict>>(seed => {{chain}});
                """,
                path: "Finding.cs"
            )
        ],
        "",
        MetadataReference.CreateFromFile(typeof(ISeed<>).Assembly.Location),
        MetadataReference.CreateFromFile(typeof(IOneOf).Assembly.Location),
        MetadataReference.CreateFromFile(typeof(Conflict).Assembly.Location)
    ).Select(diagnostic => $"{diagnostic}")
);
