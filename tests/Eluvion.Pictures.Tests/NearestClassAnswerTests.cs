using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class NearestClassAnswerTests
{
    [Fact]
    public void FindsTheClassNestedInTheOneThatQualifiesItsName() =>
        Assert.Equal(
            "(string Label)",
            new NearestClassAnswer(
                new SourceDeclarations(new WishSources())
            ).Of(
                SyntaxFactory.ParseTypeName("PostTagging.Wish")
            ).ParameterList
                ?.ToString()
        );

    [Fact]
    public void FindsTheClassOfAQualifiedNameWhereAnotherIsNearer() =>
        Assert.Equal(
            "(string Label)",
            new NearestClassAnswer(
                new NearestDeclarations(
                    new SourceDeclarations(new WishSources()),
                    "App.Deletion"
                )
            ).Of(
                SyntaxFactory.ParseTypeName("Tagging.PostTagging.Wish")
            ).ParameterList
                ?.ToString()
        );

    [Fact]
    public void FindsTheNearestClassWhereNoneIsWhereTheNameSays() =>
        Assert.Equal(
            "(Guid PostId)",
            new NearestClassAnswer(
                new SourceDeclarations(new WishSources())
            ).Of(
                SyntaxFactory.ParseTypeName("Apia.Wish")
            ).ParameterList
                ?.ToString()
        );
}
