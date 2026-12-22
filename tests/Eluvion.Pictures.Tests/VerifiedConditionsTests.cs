using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class VerifiedConditionsTests
{
    [Fact]
    public void ReadsWhatEveryConditionAnswersWithAndWhy() =>
        Assert.Equal(
            ["UnknownPost: NoSuchPost, where no post is kept under the id", "BlankLabel: Unacceptable, where the label is blank"],
            new VerifiedConditions(
                new SourceDeclarations(
                    [
                        CSharpSyntaxTree.ParseText(
                            """
                            namespace App.Other;
                            /// <summary>Elsewhere</summary>
                            public sealed class UnknownPost(IBranch branch, Guid postId) : CaseEnvelope<OneOf<Tag, NoSuchPost>>(() => true, new Missing(postId));
                            namespace App.Tagging;
                            /// <summary>NoSuchPost, where no post is kept under the id</summary>
                            public sealed class UnknownPost(IBranch branch, Guid postId) : CaseEnvelope<OneOf<Tag, NoSuchPost>>(() => true, new NoSuchPost(postId));
                            /// <summary>Unacceptable, where the label is blank</summary>
                            public sealed class BlankLabel(Wish wish) : CaseEnvelope<OneOf<Tag, Unacceptable>>(() => true, new Unacceptable("blank"));
                            """
                        )
                    ]
                ),
                [
                    SyntaxFactory.ParseExpression("new UnknownPost(branch, wish.PostId)"),
                    SyntaxFactory.ParseExpression("new BlankLabel(wish)")
                ],
                "App.Tagging"
            ).Select(condition => $"{condition.Name}: {condition.Answer}, {$"{condition.Txt}".Split(", ", 2)[1]}")
        );

    [Fact]
    public void AnswersAConditionByItsPlace() =>
        Assert.Equal(
            "BlankLabel",
            new VerifiedConditions(
                new SourceDeclarations(
                    [
                        CSharpSyntaxTree.ParseText(
                            """
                            /// <summary>Unacceptable, where the label is blank</summary>
                            public sealed class BlankLabel(Wish wish) : CaseEnvelope<OneOf<Tag, Unacceptable>>(() => true, new Unacceptable("blank"));
                            """
                        )
                    ]
                ),
                [
                    SyntaxFactory.ParseExpression("new UnknownPost(branch, wish.PostId)"),
                    SyntaxFactory.ParseExpression("new BlankLabel(wish)")
                ],
                ""
            ).ElementAt(1)
                .Name
        );
}
