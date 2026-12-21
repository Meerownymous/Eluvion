using System.Text.Json.Nodes;
using Eluvion.Watch;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class UnionLabelTests
{
    [Fact]
    public void WritesTheValueTheUnionHolds() =>
        Assert.Equal(
            ["7"],
            new UnionLabel(new ReadableLabel())
                .Written(
                    OneOf.OneOf<int, string>.FromT0(7)
                )
        );

    [Fact]
    public void WritesNothingThatIsNoUnion() =>
        Assert.Empty(
            new UnionLabel(new ReadableLabel())
                .Written(7)
        );
}

public sealed class TextLabelTests
{
    [Fact]
    public void WritesATextReadable() =>
        Assert.Equal(
            ["Post { PostId = 92d6… }"],
            new TextLabel()
                .Written("Post { PostId = 92d65918-d469-49f5-a334-feaaba433dd4 }")
        );

    [Fact]
    public void WritesNothingThatIsNoText() =>
        Assert.Empty(
            new TextLabel()
                .Written(7)
        );
}

public sealed class CountLabelTests
{
    [Fact]
    public void CountsWhatTheCollectionHolds() =>
        Assert.Equal(
            ["3 Guids"],
            new CountLabel()
                .Written(new List<Guid> { Guid.Empty, Guid.Empty, Guid.Empty })
        );

    [Fact]
    public void CountsOneWithoutAnS() =>
        Assert.Equal(
            ["1 Guid"],
            new CountLabel()
                .Written(new[] { Guid.Empty })
        );

    [Fact]
    public void WritesNothingThatIsNoCollection() =>
        Assert.Empty(
            new CountLabel()
                .Written(7)
        );
}

public sealed class GenericLabelTests
{
    [Fact]
    public void WritesAGenericValueByItsNameAndWhatItIsOf() =>
        Assert.Equal(
            ["GivenScalar<List<PostAndLabels>>"],
            new GenericLabel()
                .Written(
                    new GivenScalar<List<PostAndLabels>>([])
                )
        );

    [Fact]
    public void WritesNothingOfAValueThatWritesItself() =>
        Assert.Empty(
            new GenericLabel()
                .Written(
                    new PostAndLabels("Hi", [])
                )
        );
}

public sealed class ReadableLabelTests
{
    [Fact]
    public void WritesAUnionByItsValueAlone() =>
        Assert.Equal(
            ["Like { Id = 7 }"],
            new ReadableLabel()
                .Written(
                    OneOf.OneOf<Like, int>.FromT0(
                        new Like(7)
                    )
                )
        );

    [Fact]
    public void WritesNothingAsAnEmptyText() =>
        Assert.Equal(
            [""],
            new ReadableLabel()
                .Written(
                    // a use case may yield nothing, as the first of no likes is
                    Array.Empty<Like>()
                        .FirstOrDefault()
                )
        );
}

public sealed class ThrownLabelTests
{
    [Fact]
    public void WritesAnExceptionByTheNameOfItsClassAndItsMessage() =>
        Assert.Equal(
            ["InvalidOperationException: broken"],
            new ThrownLabel()
                .Written(
                    new InvalidOperationException("broken")
                )
        );

    [Fact]
    public void WritesNothingThatIsNoException() =>
        Assert.Empty(
            new ThrownLabel()
                .Written("broken")
        );
}

public sealed class FirstLabelTests
{
    [Fact]
    public void WritesByTheFirstLabelThatWritesTheValue() =>
        Assert.Equal(
            ["3 Guids"],
            new FirstLabel(
                new TextLabel(),
                new CountLabel(),
                new ReadableLabel()
            ).Written(new List<Guid> { Guid.Empty, Guid.Empty, Guid.Empty })
        );
}

public sealed class ValueLabelTests
{
    [Fact]
    public void CountsTheCollectionAUnionHolds() =>
        Assert.Equal(
            ["2 Strings"],
            new ValueLabel()
                .Written(
                    OneOf.OneOf<List<string>, int>.FromT0(["Hi", "Ho"])
                )
        );

    [Fact]
    public void WritesATextAsItself() =>
        Assert.Equal(
            ["Hi"],
            new ValueLabel()
                .Written("Hi")
        );
}

public sealed class ClassLabelTests
{
    [Fact]
    public void WritesTheClassWithWhatItIsOf() =>
        Assert.Equal(
            ["Eluvion.Pictures.Tests.GivenScalar`1[System.Int32]"],
            new ClassLabel()
                .Written(
                    new GivenScalar<int>(7)
                )
        );

    [Fact]
    public void WritesTheClassOfAStepThatWritesItselfOtherwise() =>
        Assert.Equal(
            ["Eluvion.Pictures.Tests.SelfWrittenCraft"],
            new ClassLabel()
                .Written(new SelfWrittenCraft())
        );

    [Fact]
    public void WritesTheClassOfAnException() =>
        Assert.Equal(
            ["System.InvalidOperationException"],
            new ClassLabel()
                .Written(
                    new InvalidOperationException("broken")
                )
        );
}

public sealed class BareLabelTests
{
    [Fact]
    public void NamesAClassWithoutWhatItIsOf() =>
        Assert.Equal(
            ["OptEmpty"],
            new BareLabel(new VerbatimTextLabel())
                .Written("Tonga.Optional.OptEmpty`1[OneOf.OneOf`2[App.AsBlob`1[App.Photo],App.NoSuchPhoto]]")
        );

    [Fact]
    public void NamesAClassNestedInAnother() =>
        Assert.Equal(
            ["Wish"],
            new BareLabel(new VerbatimTextLabel())
                .Written("App.PostTagging+Wish")
        );

    [Fact]
    public void NamesTheItemsOfAnArray() =>
        Assert.Equal(
            ["Post"],
            new BareLabel(new VerbatimTextLabel())
                .Written("App.Post[]")
        );
}

public sealed class QualifiedLabelTests
{
    [Fact]
    public void WritesTheNamespaceAndNameOfTheClass() =>
        Assert.Equal(
            ["Eluvion.Pictures.Tests.GivenScalar"],
            new QualifiedLabel(new VerbatimTextLabel())
                .Written("Eluvion.Pictures.Tests.GivenScalar`1[System.Int32]")
        );
}

public sealed class NamedLabelTests
{
    [Fact]
    public void NamesAClassByItsNameAndWhatItIsOf() =>
        Assert.Equal(
            ["OptEmpty<OneOf<AsBlob<Photo>, NoSuchPhoto>>"],
            new NamedLabel(new VerbatimTextLabel())
                .Written("Tonga.Optional.OptEmpty`1[OneOf.OneOf`2[App.AsBlob`1[App.Photo],App.NoSuchPhoto]]")
        );

    [Fact]
    public void NamesAClassNestedInAnother() =>
        Assert.Equal(
            ["Wish"],
            new NamedLabel(new VerbatimTextLabel())
                .Written("App.PostTagging+Wish")
        );

    [Fact]
    public void KeepsTheBracketsOfAnArray() =>
        Assert.Equal(
            ["Post[]"],
            new NamedLabel(new VerbatimTextLabel())
                .Written("App.Post[]")
        );

    [Fact]
    public void KeepsTheBracketsOfAnArrayItIsOf() =>
        Assert.Equal(
            ["Dictionary<String, Post[]>"],
            new NamedLabel(new VerbatimTextLabel())
                .Written("System.Collections.Generic.Dictionary`2[System.String,App.Post[]]")
        );
}

public sealed class HeldLabelTests
{
    [Fact]
    public void HoldsTheItemsOfAnArray() =>
        Assert.Equal(
            ["Post"],
            new HeldLabel(new VerbatimTextLabel())
                .Written("App.Post[]")
        );

    [Fact]
    public void HoldsWhatAProjectionYields() =>
        Assert.Equal(
            ["Guid"],
            new HeldLabel(new VerbatimTextLabel())
                .Written("System.Linq.Enumerable+SelectListIterator`2[App.Post,System.Guid]")
        );

    [Fact]
    public void HoldsTheLastArgumentWhereAnotherHoldsACommaOfItsOwn() =>
        Assert.Equal(
            ["List"],
            new HeldLabel(new VerbatimTextLabel())
                .Written("System.Collections.Generic.Dictionary`2[OneOf.OneOf`2[App.Post,App.Tag],System.Collections.Generic.List`1[App.Post]]")
        );

    [Fact]
    public void HoldsAValueWhereTheTextTellsNothing() =>
        Assert.Equal(
            ["value"],
            new HeldLabel(new VerbatimTextLabel())
                .Written("App.Posts")
        );
}

public sealed class VerbatimTextLabelTests
{
    [Fact]
    public void WritesATextAsItStands() =>
        Assert.Equal(
            ["App.Post`1[App.Tag]"],
            new VerbatimTextLabel()
                .Written("App.Post`1[App.Tag]")
        );
}

public sealed class ClassArgumentsTests
{
    [Fact]
    public void ReadsEachArgumentWithTheBracketsOfItsOwn() =>
        Assert.Equal(
            ["System.String", "App.Post[]"],
            new ClassArguments("System.Collections.Generic.Dictionary`2[System.String,App.Post[]]")
        );
}

public sealed class InPictureTests
{
    [Fact]
    public async Task WritesTheStepByTheNameOfItsClass()
    {
        var passages = new JsonArray();
        await new InPicture(passages)
            .Act(
                new Passage(new Doubled(), Deed.Yielded, 42)
            );
        Assert.Equal("Doubled", (string?)passages[0]?["step"]);
    }

    [Fact]
    public async Task WritesTheStepByTheFullNameOfItsClass()
    {
        var passages = new JsonArray();
        await new InPicture(passages)
            .Act(
                new Passage(
                    new GivenScalar<int>(7),
                    Deed.Yielded,
                    7
                )
            );
        Assert.Equal("Eluvion.Pictures.Tests.GivenScalar", (string?)passages[0]?["type"]);
    }

    [Fact]
    public async Task WritesWhatAStepThrew()
    {
        var passages = new JsonArray();
        await new InPicture(passages)
            .Act(
                new Passage(
                    new Doubled(),
                    Deed.Threw,
                    new InvalidOperationException("broken")
                )
            );
        Assert.Equal("InvalidOperationException: broken", (string?)passages[0]?["value"]);
    }
}
