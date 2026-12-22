using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class PicturesFolderScalarTests
{
    [Fact]
    public async Task ReadsTheFolderFromTheVariableTheToolSets()
    {
        var folder = await new TempFolder()
            .Yield();
        Environment.SetEnvironmentVariable(
            new FolderVariableText()
                .Text(),
            folder
        );
        try
        {
            Assert.Equal(
                folder,
                new PicturesFolderScalar()
                    .Value()
            );
        }
        finally
        {
            // an empty value takes the variable out of the environment again
            Environment.SetEnvironmentVariable(
                new FolderVariableText()
                    .Text(),
                ""
            );
        }
    }
}
