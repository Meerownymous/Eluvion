using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class UseCasePageTests
{
    [Theory]
    [InlineData("shapes")]
    [InlineData("depth")]
    [InlineData("flow")]
    public void FillsTheTemplateThatTravelsInsideTheTool(string template) =>
        Assert.Contains(
            "<title>PostTagging in Pictures</title>",
            new UseCasePage(template, "PostTagging in Pictures", "", new JsonObject(), [])
                .Html()
        );

    [Fact]
    public void HeadsTheTableWithTheUseCase() =>
        Assert.Contains(
            "<h1>PostTagging</h1>",
            new UseCasePage("depth", "PostTagging in Depth", "", new JsonObject(), [], "PostTagging", "A tag on a post.")
                .Html()
        );

    [Fact]
    public void WritesTheDocOfTheUseCaseUnderItsName() =>
        Assert.Contains(
            "<p class=\"ucdoc\">A tag on a post &amp; its label.</p>",
            new UseCasePage("depth", "PostTagging in Depth", "", new JsonObject(), [], "PostTagging", "A tag on a post & its label.")
                .Html()
        );
}
