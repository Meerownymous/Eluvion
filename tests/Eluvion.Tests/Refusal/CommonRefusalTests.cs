using System.Text.Json;
using Eluvion.Refusal;
using OneOf;
using Xunit;

namespace Eluvion.Tests.Refusal;

public sealed class CommonRefusalTests
{
    [Fact]
    public void GivesTheTextItIsMadeOf() =>
        Assert.Equal(
            ["order", "empty", "closed", "taken"],
            new IRefusal[] { new NoSuch("order"), new Unacceptable("empty"), new Forbidden("closed"), new Conflict("taken") }
                .Select(refusal => refusal.Content())
        );

    [Fact]
    public void GivesTheObjectItIsMadeOf() =>
        Assert.Equal(
            [1, 2, 3, 4],
            new IRefusal[] { new NoSuch<int>(1), new Unacceptable<int>(2), new Forbidden<int>(3), new Conflict<int>(4) }
                .Select(refusal => refusal.Content())
        );

    [Fact]
    public void WritesItsKindAndItsText() =>
        Assert.Equal(
            "NoSuch { order }, Unacceptable { empty }, Forbidden { closed }, Conflict { taken }",
            $"{new NoSuch("order")}, {new Unacceptable("empty")}, {new Forbidden("closed")}, {new Conflict("taken")}"
        );

    [Fact]
    public void WritesItsKindAndItsObject() =>
        Assert.Equal(
            "NoSuch { 1 }, Unacceptable { 2 }, Forbidden { 3 }, Conflict { 4 }",
            $"{new NoSuch<int>(1)}, {new Unacceptable<int>(2)}, {new Forbidden<int>(3)}, {new Conflict<int>(4)}"
        );

    [Fact]
    public void GivesAnIdThatBecomesPlainJson() =>
        Assert.Equal(
            "\"00000000-0000-0000-0000-000000000000\"",
            JsonSerializer.Serialize(
                new NoSuch<Guid>(Guid.Empty)
                    .Content()
            )
        );

    [Fact]
    public void EqualsOneWithTheSameContentAsACaseOfAnOutcome() =>
        Assert.Equal<OneOf<int, NoSuch<Guid>, Conflict>>(new Conflict("taken"), new Conflict("taken"));
}
