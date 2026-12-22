using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class EluvionCompilationTests
{
    [Fact]
    public void AnswersWithTheCompilationItMadeBefore()
    {
        var eluvion = new EluvionCompilation();
        Assert.Same(eluvion.Value(), eluvion.Value());
    }
}
