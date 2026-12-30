using Eluvion.Watch;
using OneOf;

namespace Eluvion.Pictures;

/// <summary>Label for a union that uses the given label for the value it holds.</summary>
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
