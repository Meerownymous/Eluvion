namespace Eluvion.Pictures;

/// <summary>Label as pictures use it: a union by its value, a list by its count or as it comes, the rest by name.</summary>
public sealed class ValueLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
        new FirstLabel(new UnionLabel(this), new TextLabel(), new CountLabel(), new ArrivalLabel(), new GenericLabel(), new ReadableLabel())
            .Written(value);
}
