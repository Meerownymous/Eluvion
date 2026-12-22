using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class VerifiedConditionsTests
{
    [Fact]
    public void ReadsWhatEveryConditionAnswersWithAndWhy() =>
        Assert.Equal(
            [
                ("UnknownPost", "NoSuchPost", "NoSuchPost, where no post is kept under the id"),
                ("BlankLabel", "Unacceptable", "Unacceptable, where the label is blank")
            ],
            new VerifiedConditions(
                new NearestDeclarations(
                    new SourceDeclarations(
                        new ParsedSources(
                            [
                                """
                                namespace App.Other;
                                /// <summary>Elsewhere</summary>
                                public sealed class UnknownPost(IBranch branch, Guid postId) : CaseEnvelope<OneOf<Tag, NoSuchPost>>(() => true, new Missing(postId));
                                """,
                                """
                                namespace App.Tagging;
                                /// <summary>NoSuchPost, where no post is kept under the id</summary>
                                public sealed class UnknownPost(IBranch branch, Guid postId) : CaseEnvelope<OneOf<Tag, NoSuchPost>>(() => true, new NoSuchPost(postId));
                                /// <summary>Unacceptable, where the label is blank</summary>
                                public sealed class BlankLabel(Wish wish) : CaseEnvelope<OneOf<Tag, Unacceptable>>(() => true, new Unacceptable("blank"));
                                """
                            ]
                        )
                    ),
                    "App.Tagging"
                ),
                [
                    SyntaxFactory.ParseExpression("new UnknownPost(branch, wish.PostId)"),
                    SyntaxFactory.ParseExpression("new BlankLabel(wish)")
                ]
            ).Select(condition => (condition.Name, condition.Answer, condition.Txt))
        );

    [Fact]
    public void KeepsThePlaceOfAConditionNoSourceDeclares() =>
        Assert.Equal(
            "BlankLabel",
            new VerifiedConditions(
                new SourceDeclarations(
                    new ParsedSources(
                        [
                            """
                            /// <summary>Unacceptable, where the label is blank</summary>
                            public sealed class BlankLabel(Wish wish) : CaseEnvelope<OneOf<Tag, Unacceptable>>(() => true, new Unacceptable("blank"));
                            """
                        ]
                    )
                ),
                [
                    SyntaxFactory.ParseExpression("new UnknownPost(branch, wish.PostId)"),
                    SyntaxFactory.ParseExpression("new BlankLabel(wish)")
                ]
            ).ElementAt(1)
                .Name
        );
}
