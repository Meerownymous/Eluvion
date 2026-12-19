namespace Eluvion.Pictures;

/// <summary>A value written by the first of the given labels that writes it.</summary>
public sealed class FirstLabel(params ILabel[] labels) : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        labels.SelectMany(label => label.Written(value))
            .Take(1);
}
