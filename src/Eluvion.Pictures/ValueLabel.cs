namespace Eluvion.Pictures;

/// <summary>
/// A value as a picture writes it: a union by the value it holds, a collection by how many it holds and of what, a
/// generic value that writes nothing of its own by its name and its types, and everything else by its text.
/// </summary>
public sealed class ValueLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new FirstLabel(
            new UnionLabel(this),
            new TextLabel(),
            new CountLabel(),
            new GenericLabel(),
            new ReadableLabel()
        )
            .Written(value);
}
