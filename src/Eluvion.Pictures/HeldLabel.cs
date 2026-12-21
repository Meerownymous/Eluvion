using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>A collection's class as .NET writes it, written as what it holds: an array's item, its last argument, or a value where neither tells.</summary>
public sealed class HeldLabel : ILabel
{
    private const string PARTS = @"^(?<name>[^\[]+?)(?:`\d+)?(?:\[(?<of>.+?)\])?(?<array>(?:\[\])*)$";

    // one argument of the class, the commas inside its own brackets left alone
    private const string ARGUMENT = @"(?:[^,\[\]]|\[(?<open>)|\](?<-open>)|(?(open),|(?!)))+";

    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<string>()
            .Select(text =>
                Array(text).Length > 0
                    ? Bare(text)
                    : Of(text)
                        .Select(argument => $"{Bare(argument)}{Array(argument)}")
                        .DefaultIfEmpty("value")
                        .Last()
            );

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
