namespace Eluvion.Pictures;

/// <summary>Label that puts the given label in the plural, without a second s if the name already ends in one: PostAndLabels.</summary>
public sealed class PluralLabel(ILabel inner) : ILabel
{
    public IEnumerable<string> Written(object value) =>
        inner.Written(value)
            .Select(item => item.EndsWith('s') ? item : $"{item}s");
}
