namespace Eluvion.Pictures;

/// <summary>A value written by the given label in the plural, with no second s behind a name that ends in one: PostAndLabels.</summary>
public sealed class PluralLabel(ILabel inner) : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        inner.Written(value)
            .Select(item => item.EndsWith('s') ? item : $"{item}s");
}
