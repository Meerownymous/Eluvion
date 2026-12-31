using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers;

/// <summary>Descriptor of a rule that is an error and has its own page.</summary>
public sealed class PagedDescriptor(string id, string title, string message) : ScalarEnvelope<DiagnosticDescriptor>(() =>
    new DiagnosticDescriptor(
        id,
        title,
        message,
        "Eluvion",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        helpLinkUri: $"https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/{id}.md"
    )
);
