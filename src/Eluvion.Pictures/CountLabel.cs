using System.Collections;

namespace Eluvion.Pictures;

/// <summary>A collection, written as how many it holds and of what, with no second s behind a name that ends in one: 2 PostAndLabels.</summary>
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
