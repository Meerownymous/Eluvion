using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>Label for any value with its text made readable, with an id as its first four digits and a list as the class it holds.</summary>
public sealed class ReadableLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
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
