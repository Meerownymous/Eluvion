namespace Eluvion.Pictures;

/// <summary>Label that uses the first of the given labels that can write the value.</summary>
public sealed class FirstLabel(params ILabel[] labels) : ILabel
{
    public IEnumerable<string> Written(object value) =>
        labels.SelectMany(label => label.Written(value))
            .Take(1);
}
