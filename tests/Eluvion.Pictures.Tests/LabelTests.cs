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
            ["BoxedScalar<List<PostAndLabels>>"],
            new GenericLabel()
                .Written(
                    new BoxedScalar<List<PostAndLabels>>([])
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
                    // A use case may yield null, and a picture writes it: DESIGN_GUIDE.md, Null At The Boundary.
#pragma warning disable STRICT1016
                    null
#pragma warning restore STRICT1016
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

public sealed class TypeTextTests
{
    [Fact]
    public void NamesAClassByItsNameAndWhatItIsOf() =>
        Assert.Equal(
            "OptEmpty<OneOf<AsBlob<Photo>, NoSuchPhoto>>",
            new TypeText("Tonga.Optional.OptEmpty`1[OneOf.OneOf`2[App.AsBlob`1[App.Photo],App.NoSuchPhoto]]")
                .Named()
        );

    [Fact]
    public void NamesAClassNestedInAnother() =>
        Assert.Equal(
            "Wish",
            new TypeText("App.PostTagging+Wish")
                .Named()
        );

    [Fact]
    public void KeepsTheBracketsOfAnArray() =>
        Assert.Equal(
            "Post[]",
            new TypeText("App.Post[]")
                .Named()
        );

    [Fact]
    public void HoldsTheItemsOfAnArray() =>
        Assert.Equal(
            "Post",
            new TypeText("App.Post[]")
                .Held()
        );

    [Fact]
    public void HoldsWhatAProjectionYields() =>
        Assert.Equal(
            "Guid",
            new TypeText("System.Linq.Enumerable+SelectListIterator`2[App.Post,System.Guid]")
                .Held()
        );

    [Fact]
    public void HoldsAValueWhereTheTextTellsNothing() =>
        Assert.Equal(
            "value",
            new TypeText("App.Posts")
                .Held()
        );
}

public sealed class ClassNameTests
{
    [Fact]
    public void NamesTheClassOfAStep() =>
        Assert.Equal(
            "Doubled",
            new ClassName(new Doubled())
                .Short()
        );

    [Fact]
    public void WritesTheFullNameOfTheClass() =>
        Assert.Equal(
            "Eluvion.Pictures.Tests.BoxedScalar",
            new ClassName(
                new BoxedScalar<int>(7)
            ).Full()
        );

    [Fact]
    public void WritesTheClassWithWhatItIsOf() =>
        Assert.Equal(
            "Eluvion.Pictures.Tests.BoxedScalar`1[System.Int32]",
            new ClassName(
                new BoxedScalar<int>(7)
            ).Text()
        );

    [Fact]
    public void NamesTheClassOfAStepThatWritesItselfOtherwise() =>
        Assert.Equal(
            "Spoken",
            new ClassName(new Spoken())
                .Short()
        );

    [Fact]
    public void NamesTheClassOfAnException() =>
        Assert.Equal(
            "InvalidOperationException",
            new ClassName(
                new InvalidOperationException("broken")
            ).Short()
        );
}

public sealed class NotedPassageTests
{
    [Fact]
    public void WritesTheStepByTheNameOfItsClass() =>
        Assert.Equal(
            "Doubled",
            (string?)new NotedPassage(
                new Passage(new Doubled(), Deed.Yielded, 42)
            ).Json()["step"]
        );

    [Fact]
    public void WritesWhatAStepThrew() =>
        Assert.Equal(
            "InvalidOperationException: broken",
            (string?)new NotedPassage(
                new Passage(
                    new Doubled(),
                    Deed.Threw,
                    new InvalidOperationException("broken")
                )
            ).Json()["value"]
        );
}
