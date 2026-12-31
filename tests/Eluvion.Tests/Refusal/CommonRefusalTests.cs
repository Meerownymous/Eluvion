using System.Reflection;
using System.Text.Json;
using Eluvion.Misc;
using Eluvion.Refusal;
using Eluvion.Tests.Examples;
using OneOf;
using Xunit;

namespace Eluvion.Tests.Refusal;

public sealed class CommonRefusalTests
{
    [Fact]
    public void GivesWhatItIsMadeOf() =>
        Assert.Equal(
            ["tea", 7, "tea", 7, "tea", 7, "tea", 7],
            new EveryRefusal("tea", 7)
                .Select(refusal => refusal.Content())
        );

    [Fact]
    public void WritesItsKindAndItsContent() =>
        Assert.Equal(
            [
                "NoSuch { tea }", "NoSuch { 7 }", "Unacceptable { tea }", "Unacceptable { 7 }",
                "Forbidden { tea }", "Forbidden { 7 }", "Conflict { tea }", "Conflict { 7 }"
            ],
            new EveryRefusal("tea", 7)
                .Select(refusal => $"{refusal}")
        );

    [Fact]
    public void EqualsOneWithTheSameContent() =>
        Assert.Equal(new EveryRefusal("tea", 7), new EveryRefusal("tea", 7));

    [Fact]
    public void DiffersFromOneWithAnotherContent() =>
        Assert.Empty(
            new EveryRefusal("tea", 7)
                .Intersect(new EveryRefusal("milk", 8))
        );

    [Fact]
    public void EqualsOneWithTheSameContentAsACaseOfAnOutcome() =>
        Assert.Equal<OneOf<int, NoSuch<Guid>, Conflict>>(new Conflict("taken"), new Conflict("taken"));

    [Fact]
    public void GivesAnIdThatBecomesPlainJson() =>
        Assert.Equal(
            "\"00000000-0000-0000-0000-000000000000\"",
            JsonSerializer.Serialize(
                new NoSuch<Guid>(Guid.Empty)
                    .Content()
            )
        );

    [Theory]
    [ClassData(typeof(UnmadeRefusals))]
    public void ThrowsIfItWasNeverMade(IRefusal refusal) =>
        Assert.Throws<NullArrivedException>(refusal.Content);

    [Theory]
    [ClassData(typeof(UnmadeRefusals))]
    public void WritesItsKindEvenIfItWasNeverMade(IRefusal refusal) =>
        Assert.EndsWith(" {  }", $"{refusal}");

    [Theory]
    [InlineData(typeof(NoSuch))]
    [InlineData(typeof(NoSuch<int>))]
    [InlineData(typeof(Unacceptable))]
    [InlineData(typeof(Unacceptable<int>))]
    [InlineData(typeof(Forbidden))]
    [InlineData(typeof(Forbidden<int>))]
    [InlineData(typeof(Conflict<int>))]
    public void DoesNotCompileWithoutAContent(Type refusal) =>
        Assert.Contains(
            refusal.GetConstructors()
                .Where(constructor => constructor.GetParameters().Length == 0)
                .SelectMany(constructor => constructor.GetCustomAttributes<ObsoleteAttribute>()),
            obsolete => obsolete.IsError
        );
}
