namespace Eluvion.Pictures.Tool;

/// <summary>The sources of the tests that picture use cases.</summary>
public interface IPicturedSources
{
    /// <summary>The source of the test that pictures the use case of the given name under a title; none where no test does.</summary>
    IEnumerable<string> Of(string useCase, string title);

    /// <summary>The first and the last line, counted from 0, that the test of a use case and title pictures; none where no test does.</summary>
    IEnumerable<(int From, int To)> Stretch(string useCase, string title);
}
