using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Eluvion.Snippers.Options;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class UnusableOptionRuleTests
{
    [Theory]
    [InlineData("eluvion.use_case_interface = IUseCase", "No rule reads 'eluvion.use_case_interface'.")]
    [InlineData("eluvion.storing_types = Blueprint<>", "'Blueprint<>' in 'eluvion.storing_types' is no simple name. Leave out the namespace and the brackets.")]
    [InlineData("eluvion.storing_types = Blueprint\neluvion.use_case_interfaces = IUsecase", "'IUsecase' in 'eluvion.use_case_interfaces' is spelled 'IUseCase' in the code.")]
    [InlineData("eluvion.storing_types = tuple", "'tuple' in 'eluvion.storing_types' is spelled 'Tuple' in the code.")]
    [InlineData("eluvion.stored_types = Blueprint<>", "'Blueprint<>' in 'eluvion.stored_types' is no name. Leave out the brackets.")]
    [InlineData("eluvion.stored_types = Shop.entities.Blueprint", "'Shop.entities.Blueprint' in 'eluvion.stored_types' is spelled 'Shop.Entities.Blueprint' in the code.")]
    [InlineData("eluvion.stored_types = Shop.Entities.blueprint", "'Shop.Entities.blueprint' in 'eluvion.stored_types' is spelled 'Shop.Entities.Blueprint' in the code.")]
    [InlineData("eluvion.stored_types = blueprint", "'blueprint' in 'eluvion.stored_types' is spelled 'Blueprint' in the code.")]
    [InlineData("eluvion.stored_namespaces = Shop.Entities.*", "'Shop.Entities.*' in 'eluvion.stored_namespaces' is no namespace. Write its full name.")]
    [InlineData("eluvion.stored_namespaces = Shop.entities", "'Shop.entities' in 'eluvion.stored_namespaces' is spelled 'Shop.Entities' in the code.")]
    [InlineData("eluvion.union_types = Shop.Result", "'Shop.Result' in 'eluvion.union_types' is no simple name. Leave out the namespace and the brackets.")]
    public void Rule_ReportsAnOptionThatNothingCanUse(string editorConfig, string mistake) =>
        Assert.Equal(
            [$"{mistake} As long as the option is wrong, a rule may miss code that breaks it."],
            new ReportedDiagnostics(
                new UnusableOptionRule(),
                """
                namespace Shop.Entities { public sealed class Blueprint<T> { } }
                namespace Shop
                {
                    public interface IUseCase<TWish, TOutcome> { }
                    public sealed class Ordering : IUseCase<int, int> { }
                    public sealed class Paying : IUseCase<int, int> { }
                }
                """,
                editorConfig
            ).Select(diagnostic => diagnostic.GetMessage())
        );

    [Theory]
    [InlineData("")]
    [InlineData("eluvion.use_case_interfaces = IUseCase")]
    [InlineData("eluvion.stored_types = Stale, Storage.Commits.Stale")]
    [InlineData("other.use_case_interface = IUseCase")]
    [InlineData("eluvion.use_case_interfaces = IUseCase\neluvion.storing_types = Blueprint\neluvion.stored_namespaces = Shop.Data\neluvion.union_types = Result")]
    [InlineData("eluvion.stored_types =")]
    [InlineData("eluvion.stored_types = Page, Storage.Page")]
    public void Rule_PassesOptionsThatOtherProjectsNeed(string editorConfig) =>
        Assert.Empty(
            new ReportedIds(new UnusableOptionRule(), "public sealed class Page { }", editorConfig)
        );

    [Fact]
    public void Rule_ReportsAnOptionOfSeveralFilesOnce() =>
        Assert.Equal(
            ["ELV29_UnusableOption"],
            new ReportedIds(
                new UnusableOptionRule(),
                [
                    CSharpSyntaxTree.ParseText("public sealed class Cart { }", path: "Cart.g.cs"),
                    CSharpSyntaxTree.ParseText("public sealed class Page { }", path: "Page.cs"),
                    CSharpSyntaxTree.ParseText("public sealed class Shop { }", path: "Shop.cs")
                ],
                "eluvion.stored_type = Order"
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new UnusableOptionRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
