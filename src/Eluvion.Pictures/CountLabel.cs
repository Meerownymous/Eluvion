using System.Collections;

namespace Eluvion.Pictures;

/// <summary>Label for a collection with the number and name of its items, without a second s if the name already ends in one: 2 PostAndLabels.</summary>
public sealed class CountLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
#pragma warning disable SNIP1022_ClassQuestion
        value is IEnumerable items
#pragma warning restore SNIP1022_ClassQuestion
            ? new HeldLabel()
                .Written(items)
                .Select(item =>
                    Counted(
                        items.Cast<object>()
                            .Count(),
                        item
                    )
                )
            : [];

    private static string Counted(int count, string item) =>
        count == 1
            ? $"1 {item}"
            : new PluralLabel(new VerbatimTextLabel())
                .Written(item)
                .Select(items => $"{count} {items}")
                .First();
}
