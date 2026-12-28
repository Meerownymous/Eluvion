using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class VerifiedConditionsTests
{
    [Fact]
    public async Task ReadsWhatEveryConditionAnswersWithAndWhy() =>
        Assert.Equal(
            [
                ("UnknownPost", "NoSuchPost", "NoSuchPost, where no post is kept under the id"),
                ("BlankLabel", "Unacceptable", "Unacceptable, where the label is blank")
            ],
            (
                await new ReadChain(
                    "Tagging",
                    new ParsedSources(
                        [
                            """
                            namespace App.Other;
                            /// <summary>Elsewhere</summary>
                            public sealed class UnknownPost(IBranch branch, Guid postId) : SeedEnvelope<IOptional<OneOf<Tag, NoSuchPost>>>(new ConditionalSeed<OneOf<Tag, NoSuchPost>>(() => true, new Missing(postId)));
                            """,
                            """
                            namespace App.Tagging;
                            /// <summary>NoSuchPost, where no post is kept under the id</summary>
                            public sealed class UnknownPost(IBranch branch, Guid postId) : SeedEnvelope<IOptional<OneOf<Tag, NoSuchPost>>>(new ConditionalSeed<OneOf<Tag, NoSuchPost>>(() => true, new NoSuchPost(postId)));
                            /// <summary>Unacceptable, where the label is blank</summary>
                            public sealed class BlankLabel(Wish wish) : SeedEnvelope<IOptional<OneOf<Tag, Unacceptable>>>(new ConditionalSeed<OneOf<Tag, Unacceptable>>(() => true, new Unacceptable("blank")));
                            public sealed class Tagging(Wish wish, IBranch branch) : UseCaseEnvelope<Tag>(wish.AsSeed().VerifiedAgainst(new UnknownPost(branch, wish.PostId), new BlankLabel(wish)));
                            """
                        ]
                    )
                ).Yield()
            ).Rings[1]
                .Conditions
                .Select(condition => (condition.Name, condition.Answer, condition.Txt))
        );

    [Fact]
    public async Task KeepsThePlaceOfAConditionNoSourceDeclares() =>
        Assert.Equal(
            "BlankLabel",
            (
                await new ReadChain(
                    "Tagging",
                    """
                    /// <summary>Unacceptable, where the label is blank</summary>
                    public sealed class BlankLabel(Wish wish) : SeedEnvelope<IOptional<OneOf<Tag, Unacceptable>>>(new ConditionalSeed<OneOf<Tag, Unacceptable>>(() => true, new Unacceptable("blank")));
                    public sealed class Tagging(Wish wish, IBranch branch) : UseCaseEnvelope<Tag>(wish.AsSeed().VerifiedAgainst(new UnknownPost(branch, wish.PostId), new BlankLabel(wish)));
                    """
                ).Yield()
            ).Rings[1]
                .Conditions[1]
                .Name
        );
}
