using Eluvion.Watch;
using OneOf;

namespace Eluvion.Pictures;

/// <summary>A union, written as the given label writes the value it holds.</summary>
public sealed class UnionLabel(ILabel held) : ILabel
{
    public IEnumerable<string> Written(object value) =>
        // A recorded value comes as an object, and its class alone tells what it is.
#pragma warning disable STRICT1022
        value is IOneOf union
#pragma warning restore STRICT1022
            ? held.Written(
                new Boxed<object>(union.Value)
                    .Value()
            )
            : [];
}
