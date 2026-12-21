using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>A class as .NET writes it, written by its name and what it is of: <c>OptEmpty&lt;OneOf&lt;Post, NoSuchPost&gt;&gt;</c>.</summary>
public sealed class NamedLabel : ILabel
{
    private const string PARTS = @"^(?<name>[^\[]+?)(?:`\d+)?(?:\[(?<of>.+?)\])?(?<array>(?:\[\])*)$";

    // one argument of the class, the commas inside its own brackets left alone
    private const string ARGUMENT = @"(?:[^,\[\]]|\[(?<open>)|\](?<-open>)|(?(open),|(?!)))+";

    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<string>()
            .Select(Named);

    private static string Named(string text) =>
        Of(text)
            .Any()
                ? $"{Bare(text)}<{string.Join(", ", Of(text).Select(Named))}>{Array(text)}"
                : $"{Bare(text)}{Array(text)}";

    private static string Bare(string text) =>
        new BareLabel()
            .Written(text)
            .First();

    // what the class is of, each argument as .NET writes it
    private static IEnumerable<string> Of(string text) =>
        Regex.Matches(
            Regex.Match(text, PARTS)
                .Groups["of"].Value,
            ARGUMENT
        ).Select(argument => argument.Value);

    private static string Array(string text) =>
        Regex.Match(text, PARTS)
            .Groups["array"].Value;
}
