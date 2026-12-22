using Eluvion.Pictures.Tool;
using Tonga.IO;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class ProjectUsingsTests
{
    [Theory]
    [InlineData("""Include="App.Posts" """, new[] { "using App.Posts;" })]
    [InlineData("""Include="App.Posts; App.Photos" """, new[] { "using App.Posts;", "using App.Photos;" })]
    [InlineData("""Include="App.Posts.Post" Alias="Entry" """, new[] { "using Entry = App.Posts.Post;" })]
    [InlineData("""Include="App.Posts.Labels" Static="true" """, new[] { "using static App.Posts.Labels;" })]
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
    public void LeavesOutAUsingOfTheSdkThatTheProjectRemoves()
    {
        using var folder = new TempDirectory();
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, "App.csproj"),
            """<Project><PropertyGroup><ImplicitUsings>enable</ImplicitUsings></PropertyGroup><ItemGroup><Using Remove="System.IO" /></ItemGroup></Project>"""
        );
        Assert.DoesNotContain(
            "using System.IO;",
            new ProjectUsings(folder.Value().FullName)
        );
    }

    [Theory]
    [InlineData("enable", "using System.Collections.Generic;")]
    [InlineData("true", "using System.Collections.Generic;")]
    [InlineData("disable")]
    public void WritesTheUsingsThatTheSdkAddsWhereTheProjectAsksForThem(string stated, params string[] written)
    {
        using var folder = new TempDirectory();
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, "App.csproj"),
            $"<Project><PropertyGroup><ImplicitUsings>{stated}</ImplicitUsings></PropertyGroup></Project>"
        );
        Assert.Equal(
            written,
            new ProjectUsings(folder.Value().FullName)
                .Where(each => each.Contains("Generic"))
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
            ["using Nearer;"],
            new ProjectUsings(
                nearer.CreateSubdirectory("App")
                    .FullName
            )
        );
    }
}
