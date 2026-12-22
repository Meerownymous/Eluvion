using System.Collections;
using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>The arguments of a class as .NET writes it, each as .NET writes it: <c>System.String</c> and <c>App.Post[]</c> of <c>Dictionary`2[System.String,App.Post[]]</c>.</summary>
public sealed class ClassArguments(string text) : IEnumerable<string>
{
    // what the class is of, in the brackets behind its name
    private const string OF = @"^[^\[]+?(?:`\d+)?(?:\[(?<of>.+?)\])?(?:\[\])*$";

    // one argument of the class, the commas inside its own brackets left alone
    private const string ARGUMENT = @"(?:[^,\[\]]|\[(?<open>)|\](?<-open>)|(?(open),|(?!)))+";

    public IEnumerator<string> GetEnumerator() =>
        Regex.Matches(
            Regex.Match(text, OF)
                .Groups["of"].Value,
            ARGUMENT
        ).Select(argument => argument.Value)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
