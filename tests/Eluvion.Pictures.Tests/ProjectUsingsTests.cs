using Eluvion.Pictures.Tool;
using Tonga.IO;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class ProjectUsingsTests
{
    [Theory]
    [InlineData("""Include="App.Posts" """, new[] { "global using App.Posts;" })]
    [InlineData("""Include="App.Posts; App.Photos" """, new[] { "global using App.Posts;", "global using App.Photos;" })]
    [InlineData("""Include="App.Posts.Post" Alias="Entry" """, new[] { "global using Entry = App.Posts.Post;" })]
    [InlineData("""Include="App.Posts.Labels" Static="true" """, new[] { "global using static App.Posts.Labels;" })]
    [InlineData("""Remove="System.IO" """, new string[0])]
    public void WritesAUsingOfTheProjectFileAsCSharpDoes(string stated, string[] written)
    {
        using var folder = new TempDirectory();
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, "App.csproj"),
            $"<Project><ItemGroup><Using {stated}/></ItemGroup></Project>"
        );
        Assert.Equal(
            written,
            new ProjectUsings(folder.Value().FullName)
        );
    }

    [Fact]
    public void ReadsTheNearestPropsAboveTheFolderAlone()
    {
        using var folder = new TempDirectory();
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, "Directory.Build.props"),
            """<Project><ItemGroup><Using Include="Farther" /></ItemGroup></Project>"""
        );
        var nearer = folder.Value()
            .CreateSubdirectory("src");
        File.WriteAllText(
            Path.Combine(nearer.FullName, "Directory.Build.props"),
            """<Project><ItemGroup><Using Include="Nearer" /></ItemGroup></Project>"""
        );
        Assert.Equal(
            ["global using Nearer;"],
            new ProjectUsings(
                nearer.CreateSubdirectory("App")
                    .FullName
            )
        );
    }
}
