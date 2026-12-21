using Orders.Tests.Readme;
using Xunit;

namespace Orders.Tests;

public sealed class ReadmePicturesTests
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
}
