using System.Text.Json.Nodes;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Tonga;

namespace Eluvion.Pictures.Tests;

/// <summary>Class and interface of the CraftSwitch from the given shapes, both written with the classes in their angle brackets.</summary>
public sealed class WrittenSwitch(ISeed<JsonNode> shapes) : SeedEnvelope<IEnumerable<string>>(new WrittenShape("CraftSwitch", shapes))
{
    /// <summary>CraftSwitch in which a use case in the given sources runs its refusals, compiled against Eluvion.</summary>
    public WrittenSwitch(string useCase, IEnumerable<SyntaxTree> sources, IScalar<Compilation> eluvion) : this(new DrawnShapes(useCase, sources, eluvion))
    { }

    /// <summary>CraftSwitch in which a use case in the given source runs its refusals, compiled without Eluvion.</summary>
    public WrittenSwitch(string useCase, string source) : this(new DrawnShapes(useCase, source))
    { }
}
