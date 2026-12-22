using Eluvion.Pictures.Tool;
using Tonga.IO;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class ProjectUsingsTests
{
    [Theory]
    [InlineData("""Include="App.Posts" """, "using App.Posts;")]
    [InlineData("""Include="App.Posts; App.Photos" """, "using App.Posts;", "using App.Photos;")]
    [InlineData("""Include="App.Posts.Post" Alias="Entry" """, "using Entry = App.Posts.Post;")]
    [InlineData("""Include="App.Posts.Labels" Static="true" """, "using static App.Posts.Labels;")]
    [InlineData("""Remove="System.IO" """)]
    public async Task WritesAUsingOfTheProjectFileAsCSharpDoes(string stated, params string[] written) =>
        Assert.Equal(
            written,
            await new StatedUsings($"<ItemGroup><Using {stated}/></ItemGroup>")
                .Yield()
        );

    [Theory]
    [InlineData("""<Using Include="System.Math" Static="true" /><Using Remove="System.Math" />""")]
    [InlineData("""<Using Include="App.Posts.Post" Alias="Entry" /><Using Remove="App.Posts.Post" />""")]
    [InlineData("""<Using Include="App.Posts" /><Using Remove="app.posts" />""")]
    [InlineData("""<Using Include="App.Posts; App.Photos" /><Using Remove="App.Photos; App.Posts" />""")]
    [InlineData("""<Using Remove="App.Posts" /><Using Include="App.Posts" />""", "using App.Posts;")]
    [InlineData("""<Using Include="App.Posts" /><Using Include="App.Posts" />""", "using App.Posts;")]
    [InlineData("""<Using Include="App.Posts" /><Using Remove="App.Posts" Condition="'$(OS)' == 'Unix'" />""", "using App.Posts;")]
    public async Task RemovesTheUsingsAheadByTheirName(string items, params string[] written) =>
        Assert.Equal(
            written,
            await new StatedUsings($"<ItemGroup>{items}</ItemGroup>")
                .Yield()
        );

    [Fact]
    public async Task LeavesOutAUsingOfTheSdkThatTheProjectRemoves() =>
        Assert.DoesNotContain(
            "using System.IO;",
            await new StatedUsings("""<PropertyGroup><ImplicitUsings>enable</ImplicitUsings></PropertyGroup><ItemGroup><Using Remove="System.IO" /></ItemGroup>""")
                .Yield()
        );

    [Fact]
    public async Task KeepsAUsingOfTheSdkThatThePropsRemoveAheadOfIt() =>
        Assert.Contains(
            "using System.IO;",
            await new StatedUsings(
                "<PropertyGroup><ImplicitUsings>enable</ImplicitUsings></PropertyGroup>",
                """<ItemGroup><Using Remove="System.IO" /></ItemGroup>"""
            ).Yield()
        );

    [Fact]
    public async Task LeavesOutAUsingOfThePropsThatTheProjectRemoves() =>
        Assert.Empty(
            await new StatedUsings(
                """<ItemGroup><Using Remove="App.Posts" /></ItemGroup>""",
                """<ItemGroup><Using Include="App.Posts" /></ItemGroup>"""
            ).Yield()
        );

    [Theory]
    [InlineData("<ImplicitUsings>enable</ImplicitUsings>", "", "using System.Collections.Generic;")]
    [InlineData("<ImplicitUsings>true</ImplicitUsings>", "", "using System.Collections.Generic;")]
    [InlineData("<ImplicitUsings>disable</ImplicitUsings>", "")]
    [InlineData("<ImplicitUsings>enable</ImplicitUsings><ImplicitUsings Condition=\"'$(OS)' == 'Unix'\">disable</ImplicitUsings>", "", "using System.Collections.Generic;")]
    [InlineData("<ImplicitUsings Condition=\"'$(OS)' == 'Unix'\">enable</ImplicitUsings>", "", "using System.Collections.Generic;")]
    [InlineData("", "<ImplicitUsings>enable</ImplicitUsings>", "using System.Collections.Generic;")]
    [InlineData("<ImplicitUsings>disable</ImplicitUsings>", "<ImplicitUsings>enable</ImplicitUsings>")]
    [InlineData("<ImplicitUsings>enable</ImplicitUsings>", "<ImplicitUsings>disable</ImplicitUsings>", "using System.Collections.Generic;")]
    public async Task WritesTheUsingsThatTheSdkAddsWhereTheProjectAsksForThem(string project, string props, params string[] written) =>
        Assert.Equal(
            written,
            (
                await new StatedUsings($"<PropertyGroup>{project}</PropertyGroup>", $"<PropertyGroup>{props}</PropertyGroup>")
                    .Yield()
            ).Where(each => each.Contains("Generic"))
        );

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
