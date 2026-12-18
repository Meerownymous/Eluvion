using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>
/// Any value, written as its text made readable: a union writes its value behind the full name of its type, as OneOf
/// does, and the value alone tells it; an id is cut to its first four digits, which tell ids apart on a picture and
/// leave it readable; a list inside a record writes the full name of its own type, which says only what it holds:
/// Changed[]. Nothing is written as an empty text.
/// </summary>
public sealed class ReadableLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        [
            Regex.Replace(
                Regex.Replace(
                    Regex.Replace(
                        Regex.Replace($"{value}", @"^(?:[A-Za-z_]\w*\.)+[A-Za-z_]\w*: ", ""),
                        @"[^\s,{}=\[\]]*`\d+\[([^\[\]]*)\]",
                        list =>
                            string.Join(
                                ", ",
                                list.Groups[1].Value.Split(',')
                                    .Select(held =>
                                        held.Trim()
                                            .Split('.')[^1]
                                    )
                            ) is var held && held.Contains(',')
                                    ? $"({held})[]"
                                    : $"{held}[]"
                    ),
                    @"\b(?:[A-Za-z_]\w*\.)+([A-Za-z_]\w*)\[\]",
                    "$1[]"
                ),
                @"\b([0-9a-fA-F]{4})[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}\b",
                "$1…"
            )
        ];
}
