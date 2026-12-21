using System.Collections;

namespace Eluvion.Pictures;

/// <summary>A collection, written as how many it holds and of what, with no second s behind a name that ends in one: 2 PostAndLabels.</summary>
public sealed class CountLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<IEnumerable>()
            .Select(items =>
                Counted(
                    items.Cast<object>()
                        .Count(),
                    new TypeText(
                        new ClassName(items)
                            .Text()
                    ).Held()
                )
            );

    private static string Counted(int count, string item) =>
        count == 1
            ? $"1 {item}"
            : item.EndsWith('s')
                ? $"{count} {item}"
                : $"{count} {item}s";
}
