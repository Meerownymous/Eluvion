using System.Collections;

namespace Eluvion.Pictures;

/// <summary>A collection, written as how many it holds and of what, with no second s behind a name that ends in one: 2 PostAndLabels.</summary>
public sealed class CountLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        // A recorded value comes as an object, and its class alone tells what it is.
#pragma warning disable STRICT1022
        value is IEnumerable items
#pragma warning restore STRICT1022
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
