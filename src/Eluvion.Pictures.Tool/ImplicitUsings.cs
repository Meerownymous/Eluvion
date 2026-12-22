using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The usings that the SDK of .NET adds to a project with ImplicitUsings, each as C# writes it.</summary>
public sealed class ImplicitUsings() : EnumerableEnvelope<string>(
    new[]
    {
        "System",
        "System.Collections.Generic",
        "System.IO",
        "System.Linq",
        "System.Net.Http",
        "System.Threading",
        "System.Threading.Tasks"
    }.AsMapped(name => $"using {name};")
);
