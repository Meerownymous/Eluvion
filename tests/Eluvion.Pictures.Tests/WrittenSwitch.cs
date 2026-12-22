using System.Text.Json.Nodes;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Tonga;

namespace Eluvion.Pictures.Tests;

/// <summary>The CraftSwitch among the given shapes, as its class and its interface, written with what each is of.</summary>
public sealed class WrittenSwitch(ISeed<JsonNode> shapes) : SeedEnvelope<IEnumerable<string?>>(new WrittenShape("CraftSwitch", shapes))
{
    /// <summary>The CraftSwitch that the named use case of the given sources runs its refusals in, compiled against Eluvion.</summary>
    public WrittenSwitch(string useCase, IEnumerable<SyntaxTree> sources, IScalar<Compilation> eluvion) : this(new DrawnShapes(useCase, sources, eluvion))
    { }

    /// <summary>The CraftSwitch that the named use case of the given source runs its refusals in, compiled without Eluvion.</summary>
    public WrittenSwitch(string useCase, string source) : this(new DrawnShapes(useCase, source))
    { }
}
