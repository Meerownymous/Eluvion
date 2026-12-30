using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Namespaces that the .NET SDK adds as usings to a project with ImplicitUsings.</summary>
public sealed class ImplicitUsings() : EnumerableEnvelope<string>(
    [
        "System",
        "System.Collections.Generic",
        "System.IO",
        "System.Linq",
        "System.Net.Http",
        "System.Threading",
        "System.Threading.Tasks"
    ]
);
