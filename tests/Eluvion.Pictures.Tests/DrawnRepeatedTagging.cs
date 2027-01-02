using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>Drawing of a tagging whose first commit meets a conflict and whose second one succeeds.</summary>
public sealed class DrawnRepeatedTagging() : SeedEnvelope<JsonObject>(
    new AsSeed<JsonObject>(async () =>
        new RunDrawing(
            await new ReadChain(
                "Tagging",
                """
                public sealed class Tagging(IMemorizing memory) : UseCaseEnvelope<Wish, OneOf<Success, Conflict>>(wish =>
                    wish.RetryingWhen(
                        outcome => outcome is { Value: Conflict },
                        attempts: 2,
                        seed =>
                        {
                            var branch = memory.NewBranch();
                            return seed
                                .VerifiedAgainst(new UnknownPost(branch))
                                .Craft(new WishAsTag())
                                .Craft(new Committed(branch));
                        }
                    )
                );
                """
            ).Yield(),
            new Picture(
                "tags in the second attempt",
                [
                    new PicturedPassage("CraftSwitch", "Took", "Wish"),
                    new PicturedPassage("WishAsTag", "Took", "Wish"),
                    new PicturedPassage("WishAsTag", "Yielded", "Tag"),
                    new PicturedPassage("Committed", "Took", "Tag"),
                    new PicturedPassage("Committed", "Yielded", "Conflict"),
                    new PicturedPassage("CraftSwitch", "Yielded", "Conflict"),
                    new PicturedPassage("CraftSwitch", "Took", "Wish"),
                    new PicturedPassage("WishAsTag", "Took", "Wish"),
                    new PicturedPassage("WishAsTag", "Yielded", "Tag"),
                    new PicturedPassage("Committed", "Took", "Tag"),
                    new PicturedPassage("Committed", "Yielded", "Success"),
                    new PicturedPassage("CraftSwitch", "Yielded", "Success"),
                    new PicturedPassage("Tagging", "Yielded", "Success")
                ],
                "Tagging",
                "Success"
            )
        ).Json()
            .AsObject()
    )
);
