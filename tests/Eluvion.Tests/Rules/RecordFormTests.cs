using Eluvion.Snippers.Records;
using Eluvion.Tests.Examples;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class RecordFormTests
{
    [Fact]
    public void Rules_ReportAPartBesideItsOwnerOnce() =>
        Assert.Equal(
            ["ELV27_SurplusNesting"],
            new ReportedDiagnostics(
                [
                    new ForeignRecordRule(), new ScatteredPartRule(), new SurplusNestingRule()
                ],
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        namespace Eluvion { public interface IUseCase<TWish, TOutcome> { } }
                        public sealed class Ordering : Eluvion.IUseCase<int, Ordering.Placed>
                        {
                            public sealed record Placed(Line[] Lines);
                            public sealed record Line(int Id);
                        }
                        """,
                        path: "Ordering.cs"
                    )
                ],
                ""
            ).Select(diagnostic => diagnostic.Id)
        );

    [Fact]
    public void Rules_PassARecordOfAnotherProject() =>
        Assert.Empty(
            new ReportedDiagnostics(
                [
                    new ForeignRecordRule(), new ScatteredPartRule(), new SurplusNestingRule()
                ],
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        namespace Eluvion { public interface IUseCase<TWish, TOutcome> { } }
                        public sealed class Ordering : Eluvion.IUseCase<Shop.Period, Ordering.Placed>
                        {
                            public sealed record Placed(Shop.Period Period);
                        }
                        public sealed class Paying : Eluvion.IUseCase<int, Shop.Period> { }
                        """,
                        path: "Ordering.cs"
                    )
                ],
                "",
                CSharpCompilation.Create(
                    "Shop",
                    [
                        CSharpSyntaxTree.ParseText("namespace Shop { public sealed record Period(int Days); }")
                    ],
                    new PlatformReferences(),
                    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                ).ToMetadataReference()
            )
        );
}
