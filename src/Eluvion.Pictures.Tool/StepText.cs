using System.Text.RegularExpressions;

namespace Eluvion.Pictures.Tool;

/// <summary>What a step does, read from the given doc comment as a verb phrase, or the fallback where the comment tells nothing.</summary>
public sealed class StepText(string doc, string fallback) : IText
{
    private readonly (string Pattern, string Replacement)[] subjects =
    [
        (@"^An? (?:effect|trigger|flow|seed|craft) that (.*)$", "$1"),
        (@"^An? \w+ whose value is (.*)$", "yields a value $1"),
        (@"^An? (?:effect|trigger|flow|seed|craft) (\w+)ing\b(.*)$", "$1s$2"),
        (@"^The fact that (.*)$", "$1")
    ];

    public string Text()
    {
        var sentence = Regex.Split(doc, @"(?<=\.)\s")[0]
            .TrimEnd('.');
        sentence = Regex.Split(sentence, ": |; ")[0];
        if (sentence.Length > 80) sentence = sentence.Split(", ")[0];
        return sentence.Length == 0
            ? fallback
            : subjects.Where(subject => Regex.IsMatch(sentence, subject.Pattern))
                .Select(subject => Regex.Replace(sentence, subject.Pattern, subject.Replacement))
                .DefaultIfEmpty(
                    "yields " + char.ToLowerInvariant(sentence[0]) + sentence[1..]
                ).First();
    }
}
