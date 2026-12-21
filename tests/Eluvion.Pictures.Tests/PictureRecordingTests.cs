using Eluvion.Extend;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class PictureRecordingTests
{
    [Fact]
    public async Task WritesTheTitle()
    {
        var folder = await new TempFolder()
            .Yield();
        await new PictureRecording("doubles", folder)
            .Record(
                new Passage(typeof(Doubled), Deed.Yielded, 42)
            );
        Assert.Equal(
            "doubles",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Title
        );
    }

    [Fact]
    public async Task WritesTheStepByTheNameOfItsClass()
    {
        var folder = await new TempFolder()
            .Yield();
        await new PictureRecording("doubles", folder)
            .Record(
                new Passage(typeof(GivenScalar<int>), Deed.Yielded, 7)
            );
        Assert.Equal(
            "GivenScalar",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Passages[0].Step
        );
    }

    [Fact]
    public async Task WritesTheStepByTheFullNameOfItsClass()
    {
        var folder = await new TempFolder()
            .Yield();
        await new PictureRecording("doubles", folder)
            .Record(
                new Passage(typeof(GivenScalar<int>), Deed.Yielded, 7)
            );
        Assert.Equal(
            "Eluvion.Pictures.Tests.GivenScalar",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Passages[0].FullName
        );
    }

    [Fact]
    public async Task WritesWhatAStepThrew()
    {
        var folder = await new TempFolder()
            .Yield();
        await new PictureRecording("breaks", folder)
            .Record(
                new Passage(
                    typeof(Doubled),
                    Deed.Threw,
                    new InvalidOperationException("broken")
                )
            );
        Assert.Equal(
            "InvalidOperationException: broken",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Passages[0].Value
        );
    }

    [Fact]
    public async Task KeepsEveryPassageOfTheRunInOnePicture()
    {
        var folder = await new TempFolder()
            .Yield();
        var recording = new PictureRecording("doubles", folder);
        await recording.Record(
            new Passage(typeof(Doubled), Deed.Took, 21)
        );
        await recording.Record(
            new Passage(typeof(Doubled), Deed.Yielded, 42)
        );
        Assert.Equal(
            ["Took 21", "Yielded 42"],
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Passages
                .Select(passage => $"{passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task WritesTheRunAsOneIndentedPicture()
    {
        var folder = await new TempFolder()
            .Yield();
        var recording = new PictureRecording("doubles", folder);
        await recording.Record(
            new Passage(typeof(Doubled), Deed.Took, 21)
        );
        await recording.Record(
            new Passage(typeof(Doubled), Deed.Yielded, "Grüße <42>")
        );
        await recording.Record(
            new Passage(
                typeof(Doubled),
                Deed.Threw,
                new InvalidOperationException("broken")
            )
        );
        Assert.Equal(
            """
            {
              "title": "doubles",
              "passages": [
                {
                  "step": "Doubled",
                  "type": "Eluvion.Pictures.Tests.Doubled",
                  "deed": "Took",
                  "value": "21"
                },
                {
                  "step": "Doubled",
                  "type": "Eluvion.Pictures.Tests.Doubled",
                  "deed": "Yielded",
                  "value": "Gr\u00FC\u00DFe \u003C42\u003E"
                },
                {
                  "step": "Doubled",
                  "type": "Eluvion.Pictures.Tests.Doubled",
                  "deed": "Threw",
                  "value": "InvalidOperationException: broken"
                }
              ]
            }
            """.ReplaceLineEndings(),
            await File.ReadAllTextAsync(
                Directory.GetFiles(folder)
                    .Single()
            )
        );
    }

    [Fact]
    public async Task WritesNothingWithoutAFolder()
    {
        var folder = await new TempFolder()
            .Yield();
        await new PictureRecording("doubles", "")
            .Record(
                new Passage(typeof(Doubled), Deed.Yielded, 42)
            );
        Assert.Empty(
            Directory.GetFiles(folder)
        );
    }

    [Fact]
    public async Task WritesTheValueOfAUnionAlone() =>
        Assert.Equal(
            "Like { Id = 7 }",
            await new RecordedValue(
                OneOf.OneOf<Like, int>.FromT0(
                    new Like(7)
                )
            ).Yield()
        );

    [Fact]
    public async Task CountsAListAUnionHolds() =>
        Assert.Equal(
            "2 Strings",
            await new RecordedValue(
                OneOf.OneOf<IReadOnlyList<string>, int>.FromT0(["Hi", "Ho"])
            ).Yield()
        );

    [Fact]
    public async Task CountsAListOfANameThatEndsInSWithoutAnotherS() =>
        Assert.Equal(
            "2 PostAndLabels",
            await new RecordedValue(
                new List<PostAndLabels> { new("Hi", []), new("Ho", []) }
            ).Yield()
        );

    [Fact]
    public async Task WritesAGenericValueThatWritesNothingOfItsOwnByItsNameAndWhatItIsOf() =>
        Assert.Equal(
            "GivenScalar<PostAndLabels>",
            await new RecordedValue(
                new GivenScalar<PostAndLabels>(
                    new PostAndLabels("Hi", [])
                )
            ).Yield()
        );

    [Fact]
    public async Task CutsAnIdToItsFirstDigits() =>
        Assert.Equal(
            "Post { PostId = 92d6… }",
            await new RecordedValue("Post { PostId = 92d65918-d469-49f5-a334-feaaba433dd4 }")
                .Yield()
        );

    [Fact]
    public async Task WritesAListInARecordAsWhatItHolds() =>
        Assert.Equal(
            "Stale { Changes = Changed[], Answers = ChangedAnswer[] }",
            await new RecordedValue(
                "Stale { Changes = <>z__ReadOnlySingleElementList`1[Apia.Memory.Branch.Commit.Changed], Answers = Apia.Memory.Branch.Commit.ChangedAnswer[] }"
            ).Yield()
        );
}
