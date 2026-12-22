using System.Text.RegularExpressions;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>What a step does, read from the given doc comment as a verb phrase, or the fallback where the comment tells nothing.</summary>
public sealed class StepDescription(string doc, string fallback) : TextEnvelope(() =>
    Phrase(
        Shortened(
            Beginning(
                new TrimmedRight(
                    Beginning(doc, @"(?<=\.)\s"),
                    ['.']
                ).Str(),
                ": |; "
            )
        ),
        fallback
    )
)
{
    private const int LONGEST_SENTENCE = 80;

    // the text up to the first place that the pattern divides it at
    private static string Beginning(string text, string divider) =>
        new Split(text, divider, false)
            .First();

    private static string Shortened(string sentence) =>
        sentence.Length > LONGEST_SENTENCE
            ? Beginning(sentence, ", ")
            : sentence;

    private static string Phrase(string sentence, string fallback) =>
        sentence.Length == 0
            ? fallback
            : Subjects()
                .Where(subject => Regex.IsMatch(sentence, subject.Pattern))
                .Select(subject => Regex.Replace(sentence, subject.Pattern, subject.Replacement))
                .DefaultIfEmpty(
                    "yields " + char.ToLowerInvariant(sentence[0]) + sentence[1..]
                ).First();

    // how a doc comment names a step, each with the verb phrase that says the same
    private static (string Pattern, string Replacement)[] Subjects() =>
    [
        (@"^An? (?:effect|trigger|flow|seed|craft) that (.*)$", "$1"),
        (@"^An? \w+ whose value is (.*)$", "yields a value $1"),
        (@"^An? (?:effect|trigger|flow|seed|craft) (\w+)ing\b(.*)$", "$1s$2"),
        (@"^The fact that (.*)$", "$1")
    ];
}
