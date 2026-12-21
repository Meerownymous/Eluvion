using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>Any value, written as its text made readable: a union by its value alone, an id by four digits, a list by the class of its items.</summary>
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
