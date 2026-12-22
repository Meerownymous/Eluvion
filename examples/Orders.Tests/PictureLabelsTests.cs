using Eluvion.Pictures.Tool;
using Orders.Tests.Readme;
using Xunit;

namespace Orders.Tests;

public sealed class PictureLabelsTests
{
    [Theory]
    [ClassData(typeof(PictureSteps))]
    public void NamesStepsOfOrders(string step) =>
        Assert.Contains(
            step,
            typeof(Order).Assembly
                .GetTypes()
                .Select(declared => declared.Name)
        );

    [Theory]
    [ClassData(typeof(PictureTestTitles))]
    public void NamesAPicturedRun(string title) =>
        Assert.Contains(
            title,
            new PicturedTitles(
                new ResourceTexts("Tests", typeof(PictureLabelsTests))
            )
        );

    [Theory]
    [ClassData(typeof(PictureOutcomes))]
    public void NamesAnOutcomeOfOrders(string outcome) =>
        Assert.Contains(
            outcome,
            new UseCaseOutcomes()
                .Concat(
                    new TestExceptions(
                        new ResourceTexts("Tests", typeof(PictureLabelsTests))
                    )
                )
        );
}
