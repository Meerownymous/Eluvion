using System.Collections;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Eluvion.Tests.Examples;

/// <summary>What rules report for C# files with the lines of an .editorconfig, and every compiler error.</summary>
public sealed class ReportedDiagnostics(
    ImmutableArray<DiagnosticAnalyzer> rules,
    IEnumerable<SyntaxTree> files,
    string editorConfig = "",
    params MetadataReference[] projects
) : IEnumerable<Diagnostic>
{
    private const string THROWN_RULE = "AD0001";

    public ReportedDiagnostics(
        DiagnosticAnalyzer rule,
        IEnumerable<SyntaxTree> files,
        string editorConfig = "",
        params MetadataReference[] projects
    ) : this(
        [rule],
        files,
        editorConfig,
        projects
    )
    { }

    public ReportedDiagnostics(DiagnosticAnalyzer rule, string snippet, string editorConfig = "")
        : this(
            rule,
            [
                CSharpSyntaxTree.ParseText(snippet, path: "Snippet.cs")
            ],
            editorConfig
        )
    { }

    public IEnumerator<Diagnostic> GetEnumerator() =>
        Reported()
            .GetAwaiter()
            .GetResult()
            .Where(diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Error
                || diagnostic.Id == THROWN_RULE
                || rules.SelectMany(rule => rule.SupportedDiagnostics)
                    .Any(known => known.Id == diagnostic.Id)
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private async Task<ImmutableArray<Diagnostic>> Reported()
    {
        using var workspace = new AdhocWorkspace();
        var project = files.Aggregate(
            workspace.AddProject("Snippet", LanguageNames.CSharp)
                .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
                .AddMetadataReferences(
                    new PlatformReferences()
                        .Concat(projects)
                ).AddAnalyzerConfigDocument(
                    ".editorconfig",
                    SourceText.From($"root = true\n[*.cs]\n{editorConfig}"),
                    filePath: "/.editorconfig"
                ).Project
                .AddAnalyzerConfigDocument(
                    ".globalconfig",
                    SourceText.From($"is_global = true\n{BuildProperties()}"),
                    filePath: "/.globalconfig"
                ).Project,
            (known, file) =>
                known.AddDocument(file.FilePath, file.GetText(), filePath: $"/{file.FilePath}")
                    .Project
        );
        var compiled = new[] { await project.GetCompilationAsync() }
            .OfType<Compilation>()
            .Single();
        return await compiled.WithAnalyzers(
            rules,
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
