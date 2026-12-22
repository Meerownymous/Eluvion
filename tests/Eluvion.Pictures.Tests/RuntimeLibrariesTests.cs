using Eluvion.Pictures.Tool;
using Tonga.Enumerable;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class RuntimeLibrariesTests
{
    [Theory]
    [InlineData("Tonga.dll", true)]
    [InlineData("OneOf.dll", true)]
    [InlineData("System.Runtime.dll", true)]
    [InlineData("Eluvion.dll", false)]
    public void HoldsWhatAUseCaseIsWrittenWithButEluvionItself(string file, bool held) =>
        Assert.Equal(
            held,
            new RuntimeLibraries()
                .AsMapped(library => Path.GetFileName($"{library.Display}"))
                .Contains(file)
        );
}
