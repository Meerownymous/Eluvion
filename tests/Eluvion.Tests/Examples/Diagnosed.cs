using System.Collections.Immutable;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Tests.Examples;

/// <summary>The ids the given analyzer reports for the given piece of C#, in the order it reports them.</summary>
public sealed class Diagnosed(DiagnosticAnalyzer rule, string code) : SeedEnvelope<IEnumerable<string>>(
    async () =>
        (
            await CSharpCompilation.Create(
                nameof(Diagnosed),
                [
                    CSharpSyntaxTree.ParseText(code)
                ],
                AppDomain.CurrentDomain
                    .GetAssemblies()
                    .Where(assembly => assembly.IsDynamic is false && assembly.Location.Length > 0)
                    .Select(assembly => MetadataReference.CreateFromFile(assembly.Location)),
                new CSharpCompilationOptions(
                    OutputKind.DynamicallyLinkedLibrary,
                    nullableContextOptions: NullableContextOptions.Enable
                )
            )
                .WithAnalyzers(
                    ImmutableArray.Create(rule)
                )
                .GetAnalyzerDiagnosticsAsync()
        )
            .Select(diagnostic => diagnostic.Id)
)
{ }
