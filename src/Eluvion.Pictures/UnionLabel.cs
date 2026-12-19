using OneOf;

namespace Eluvion.Pictures;

/// <summary>A union, written as the given label writes the value it holds.</summary>
public sealed class UnionLabel(ILabel held) : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<IOneOf>()
            .SelectMany(union => held.Written(union.Value));
}
