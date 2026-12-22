using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The namespaces that the SDK of .NET adds as usings to a project with ImplicitUsings.</summary>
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
