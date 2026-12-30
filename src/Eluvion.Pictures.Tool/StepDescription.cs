using System.Text.RegularExpressions;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>What a step does, turned from its doc comment into a verb phrase, or the fallback if the comment is empty.</summary>
public sealed class StepDescription(string doc, string fallback) : TextEnvelope(() =>
    Phrase(
        Shortened(
            TextBefore(
                new TrimmedRight(
                    TextBefore(doc, @"(?<=\.)\s"),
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

    private static string TextBefore(string text, string divider) =>
        new Split(text, divider, false)
            .First();

    private static string Shortened(string sentence) =>
        sentence.Length > LONGEST_SENTENCE
            ? TextBefore(sentence, ", ")
            : sentence;

    private static string Phrase(string sentence, string fallback) =>
        sentence.Length == 0
            ? fallback
            : VerbPhrasesBySubject()
                .Where(subject => Regex.IsMatch(sentence, subject.Pattern))
                .Select(subject => Regex.Replace(sentence, subject.Pattern, subject.Replacement))
                .DefaultIfEmpty(
                    "yields " + char.ToLowerInvariant(sentence[0]) + sentence[1..]
                ).First();

    private static (string Pattern, string Replacement)[] VerbPhrasesBySubject() =>
    [
        (@"^(?:An? )?(?i:effect|trigger|flow|seed|craft) that (.*)$", "$1"),
        (@"^(?:An? )?\w+ whose value is (.*)$", "yields a value $1"),
        (@"^(?:An? )?(?i:effect|trigger|flow|seed|craft) (\w+)ing\b(.*)$", "$1s$2"),
        (@"^The fact that (.*)$", "$1")
    ];
}
