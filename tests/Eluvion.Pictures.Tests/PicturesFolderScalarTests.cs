using Eluvion.Pictures.Tool;
using Tonga.IO;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class PicturesFolderScalarTests
{
    [Fact]
    public void ReadsTheFolderFromTheVariableTheToolSets()
    {
        using var folder = new TempDirectory();
        Environment.SetEnvironmentVariable(
            new FolderVariableText()
                .Str(),
            folder.Value().FullName
        );
        try
        {
            Assert.Equal(
                folder.Value().FullName,
                new PicturesFolderScalar()
                    .Value()
            );
        }
        finally
        {
            // an empty value takes the variable out of the environment again
            Environment.SetEnvironmentVariable(
                new FolderVariableText()
                    .Str(),
                ""
            );
        }
    }
}
