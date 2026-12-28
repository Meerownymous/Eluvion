using Eluvion.Watch;
using OneOf;

namespace Eluvion.Pictures;

/// <summary>A union, written as the given label writes the value it holds.</summary>
public sealed class UnionLabel(ILabel held) : ILabel
{
    public IEnumerable<string> Written(object value) =>
#pragma warning disable SNIP1022_ClassQuestion
        value is IOneOf union
#pragma warning restore SNIP1022_ClassQuestion
            ? held.Written(
                new Boxed<object>(union.Value)
                    .Value()
            )
            : [];
}
