namespace Eluvion.Pictures;

/// <summary>A value as a picture writes it: a union by what it holds, a collection by its count, anything else by its name or text.</summary>
public sealed class ValueLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new FirstLabel(
            new UnionLabel(this),
            new TextLabel(),
            new CountLabel(),
            new GenericLabel(),
            new ReadableLabel()
        ).Written(value);
}
