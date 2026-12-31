using System.Collections;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Eluvion.Tests.Examples;

/// <summary>What a rule reports for a piece of C# with the lines of an .editorconfig, and every compiler error.</summary>
public sealed class ReportedDiagnostics(DiagnosticAnalyzer rule, string snippet, string editorConfig = "") : IEnumerable<Diagnostic>
{
    private const string THROWN_RULE = "AD0001";

    public IEnumerator<Diagnostic> GetEnumerator() =>
        Reported()
            .GetAwaiter()
            .GetResult()
            .Where(diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Error
                || diagnostic.Id == THROWN_RULE
                || rule.SupportedDiagnostics.Any(known => known.Id == diagnostic.Id)
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private async Task<ImmutableArray<Diagnostic>> Reported()
    {
        using var workspace = new AdhocWorkspace();
        var project = workspace.AddProject("Snippet", LanguageNames.CSharp)
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddMetadataReferences(
                $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}"
                    .Split(Path.PathSeparator)
                    .Select(path => MetadataReference.CreateFromFile(path))
            ).AddAnalyzerConfigDocument(
                ".editorconfig",
                SourceText.From($"root = true\n[*.cs]\n{editorConfig}"),
                filePath: "/.editorconfig"
            ).Project
            .AddAnalyzerConfigDocument(
                ".globalconfig",
                SourceText.From($"is_global = true\n{BuildProperties()}"),
                filePath: "/.globalconfig"
            ).Project
            .AddDocument("Snippet.cs", snippet, filePath: "/Snippet.cs")
            .Project;
        var compiled = new[] { await project.GetCompilationAsync() }
            .OfType<Compilation>()
            .Single();
        return await compiled.WithAnalyzers(
            ImmutableArray.Create(rule),
            project.AnalyzerOptions
        ).GetAllDiagnosticsAsync();
    }

    private string BuildProperties() =>
        string.Join(
            '\n',
            editorConfig.Split('\n')
                .Where(line => line.StartsWith("build_property."))
        );
}
