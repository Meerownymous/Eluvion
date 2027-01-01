using Eluvion.Snippers.Boilerplate;
using Eluvion.Snippers.Records;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class StoredSymbolsTests
{
    [Fact]
    public void Symbols_StopWhenTheRunIsCancelled()
    {
        var compilation = CSharpCompilation.Create(
            "Shop",
            [
                CSharpSyntaxTree.ParseText("namespace Shop.Entities { public sealed record Order(int Id); }", path: "Order.cs")
            ]
        );
        Assert.Throws<OperationCanceledException>(() =>
            new StoredSymbols(
                compilation,
                [
                    ..new DeclaredSymbols(compilation.GlobalNamespace)
                ],
                new HashSet<INamedTypeSymbol>(
                    new DeclaredSymbols(compilation.GlobalNamespace),
                    SymbolEqualityComparer.Default
                ),
                new AnalyzerOptions([]),
                new CancellationToken(true)
            ).ToArray()
        );
    }
}
