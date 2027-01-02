using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Eluvion.Snippers.Records;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class StoredRecordRuleTests
{
    [Theory]
    [InlineData("IUseCase<int, Order>", "Order is stored")]
    [InlineData("IUseCase<Order, int>", "Order is stored")]
    [InlineData("IUseCase<Order, Order>", "Order is stored")]
    [InlineData("IUseCase<int, Order[]>", "Order is stored")]
    [InlineData("IUseCase<int, (int, Order[][])>", "Order is stored")]
    [InlineData("IUseCase<int, IReadOnlyList<Order>>", "Order is stored")]
    [InlineData("IUseCase<int, Task<Dictionary<int, Order>>>", "Order is stored")]
    [InlineData("IUseCase<int, Func<Order>>", "Order is stored")]
    [InlineData("IUseCase<int, Stamp?>", "Stamp is stored as Order.Stamp")]
    [InlineData("IUseCase<int, Address>", "Address is stored as Order.Customer.Addresses")]
    [InlineData("IUseCase<int, Named>", "Named is stored as Order.Customer")]
    public void Rule_ReportsAStoredRecordInAnArgument(string boundary, string crossing) =>
        Assert.Equal(
            [$"'Ordering' lets a stored record cross IUseCase: {crossing}. Copy the values that the caller needs into a record of its own."],
            new ReportedDiagnostics(
                new StoredRecordRule(),
                $$"""
                using System; using System.Collections.Generic; using System.Threading.Tasks;
                public interface IUseCase<TWish, TOutcome> { }
                public sealed class Blueprint<T> { }
                public abstract record Named(string Name);
                public sealed record Address(string City);
                public sealed record Customer(string Name, Address[] Addresses) : Named(Name);
                public readonly record struct Stamp(int Day);
                public sealed record Order(int Id, Customer Customer, Stamp Stamp);
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                public sealed class Ordering : {{boundary}} { }
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                eluvion.storing_types = Blueprint
                """
            ).Select(diagnostic => diagnostic.GetMessage())
        );

    [Theory]
    [InlineData("public sealed record Page(Order Order);", "Page.Order: Order is stored")]
    [InlineData("public sealed record Page(Line[] Lines); public sealed record Line(Order[] Orders);", "Page.Lines.Orders: Order is stored")]
    [InlineData("public sealed record Page(int Id) { public Order Order => new(Id); }", "Page.Order: Order is stored")]
    [InlineData("public sealed class Page { public Order Order() => new(1); }", "Page.Order: Order is stored")]
    [InlineData("public sealed class Page { public bool Find(out Order order) { order = new(1); return true; } }", "Page.Find: Order is stored")]
    [InlineData("public sealed class Page { public Order Order = new(1); }", "Page.Order: Order is stored")]
    [InlineData("public delegate Order Page();", "Page.Invoke: Order is stored")]
    [InlineData("public interface IPage { Order Order(); } public sealed class Page : IPage { Order IPage.Order() => new(1); }", "Page.Order: Order is stored")]
    [InlineData("public sealed record Page(int Total) : Order(1);", "Page: Order is stored")]
    [InlineData("public sealed class Page : System.Collections.Generic.List<Order> { }", "Page: Order is stored")]
    [InlineData("public abstract record Sheet(Order Order); public sealed record Page(int Number) : Sheet(new Order(1));", "Page.Order: Order is stored")]
    [InlineData("public sealed record Page(Box<Page> Next, Box<Order> Order); public sealed record Box<T>(T Value, Box<Box<T>> Inner);", "Page.Order: Order is stored")]
    public void Rule_ReportsAStoredRecordInsideAnOutcome(string outcome, string crossing) =>
        Assert.Equal(
            [$"'Ordering' lets a stored record cross IUseCase: {crossing}. Copy the values that the caller needs into a record of its own."],
            new ReportedDiagnostics(
                new StoredRecordRule(),
                $$"""
                public interface IUseCase<TWish, TOutcome> { }
                public sealed class Blueprint<T> { }
                public record Order(int Id);
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                {{outcome}}
                public sealed class Ordering : IUseCase<int, Page> { }
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                eluvion.storing_types = Blueprint
                """
            ).Select(diagnostic => diagnostic.GetMessage())
        );

    [Theory]
    [InlineData("IUseCase<int, Mood>")]
    [InlineData("IUseCase<Guid, string>")]
    [InlineData("IUseCase<int, OrderView[]>")]
    [InlineData("IUseCase<int, Summary>")]
    [InlineData("IUseCase<int, Ledger>")]
    [InlineData("IUseCase<int, object>")]
    [InlineData("IQuestion<Order>")]
    public void Rule_PassesWhatIsNotStored(string boundary) =>
        Assert.Empty(
            new ReportedIds(
                new StoredRecordRule(),
                $$"""
                using System;
                public interface IUseCase<TWish, TOutcome> { }
                public interface IQuestion<T> { }
                public sealed class Blueprint<T> { }
                public enum Mood { Glad }
                public sealed record Summary(string Text);
                public sealed record Order(Guid Id, string Text, Mood Mood) { public Summary Summary => new(Text); }
                public sealed record OrderView(Guid Id, string Text, Mood Mood);
                public sealed class Ledger
                {
                    private readonly Order newest = new(Guid.Empty, "", Mood.Glad);
                    public static Order Sample() => new(Guid.Empty, "", Mood.Glad);
                    public string Text() => newest.Text;
                }
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                public sealed class Ordering : {{boundary}} { }
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                eluvion.storing_types = Blueprint
                """
            )
        );

    [Theory]
    [InlineData("public sealed class Ordering : UseCaseEnvelope<int, Order> { }")]
    [InlineData("public abstract class Base : IUseCase<int, Order> { } public sealed class Ordering : Base { }")]
    [InlineData("public interface IOrdering : IUseCase<int, Order> { } public sealed class Ordering : IOrdering { }")]
    [InlineData("public sealed class Ordering { public object UseCase() => new Mapped<int, Order>(); }")]
    [InlineData("public sealed class Ordering { public Mapped<int, Order> UseCase() => new(); }")]
    [InlineData("public sealed class Counting : IUseCase<int, int> { } public sealed class Ordering { public object UseCase() => new Converted<int, int, Order>(new Counting(), id => new(id)); }")]
    [InlineData("public sealed class Counting : IUseCase<int, Order> { } public sealed class Ordering { public object UseCase() => new Retrying<int, Order>(new Counting()); }")]
    public void Rule_ReportsEachBoundaryOnce(string snippet) =>
        Assert.Equal(
            ["ELV28_StoredRecord"],
            new ReportedIds(
                new StoredRecordRule(),
                $$"""
                public interface IUseCase<TWish, TOutcome> { }
                public abstract class UseCaseEnvelope<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                public sealed class Mapped<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                public sealed class Retrying<TWish, TOutcome>(IUseCase<TWish, TOutcome> inner) : IUseCase<TWish, TOutcome> { public object Inner() => inner; }
                public sealed class Converted<TWish, T, TOutcome>(IUseCase<TWish, T> inner, System.Func<T, TOutcome> convert) : IUseCase<TWish, TOutcome> { public object Parts() => (inner, convert); }
                public sealed class Blueprint<T> { }
                public record Order(int Id);
                public sealed class OrderBlueprint { public object Stored() => new Blueprint<Order[]>(); }
                {{snippet}}
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                eluvion.storing_types = Blueprint
                """
            )
        );

    [Fact]
    public void Rule_PassesAGenericDecorator() =>
        Assert.Empty(
            new ReportedIds(
                new StoredRecordRule(),
                """
                public interface IUseCase<TWish, TOutcome> { }
                public sealed class Blueprint<T> { }
                public record Order(int Id);
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                public sealed class Retrying<TWish, TOutcome>(IUseCase<TWish, TOutcome> inner) : IUseCase<TWish, TOutcome> { public object Inner() => inner; }
                public static class UseCaseSmarts
                {
                    public static IUseCase<TWish, TOutcome> Retrying<TWish, TOutcome>(this IUseCase<TWish, TOutcome> inner) => new Retrying<TWish, TOutcome>(inner);
                }
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                eluvion.storing_types = Blueprint
                """
            )
        );

    [Theory]
    [InlineData("eluvion.use_case_interfaces = IUseCase\nsnippers.inner_namespaces = Shop.Entities", "ELV28_StoredRecord,ELV28_StoredRecord")]
    [InlineData("eluvion.use_case_interfaces = IUseCase\nsnippers.inner_namespaces = Shop.Entities.Values", "ELV28_StoredRecord,ELV28_StoredRecord")]
    [InlineData("eluvion.use_case_interfaces = IUseCase\nsnippers.inner_namespaces = Shop.Ent", "")]
    [InlineData("eluvion.use_case_interfaces = IUseCase", "")]
    [InlineData("snippers.inner_namespaces = Shop.Entities", "")]
    [InlineData("", "")]
    public void Rule_ReportsWhatAnInnerNamespaceHolds(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new StoredRecordRule(),
                    """
                    namespace Shop.Entities { public sealed record Order(int Id, Values.Address Address); }
                    namespace Shop.Entities.Values { public sealed record Address(string City); public enum Mood { Glad } }
                    namespace Shop.UseCases
                    {
                        public interface IUseCase<TWish, TOutcome> { }
                        public sealed class Ordering : IUseCase<int, Shop.Entities.Order> { }
                        public sealed class Moving : IUseCase<Shop.Entities.Values.Mood, Shop.Entities.Values.Address> { }
                    }
                    """,
                    editorConfig
                )
            )
        );

    [Theory]
    [InlineData("build_property.SnippersProjects = Shop", "ELV28_StoredRecord")]
    [InlineData("", "")]
    public void Rule_TellsAProjectOfTheCodeFromAPackage(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new StoredRecordRule(),
                    [
                        CSharpSyntaxTree.ParseText(
                            """
                            public interface IUseCase<TWish, TOutcome> { }
                            public sealed class Blueprint<T> { }
                            public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                            public sealed class Ordering : IUseCase<int, Address> { }
                            """,
                            path: "Ordering.cs"
                        )
                    ],
                    $"eluvion.use_case_interfaces = IUseCase\neluvion.storing_types = Blueprint\n{editorConfig}",
                    CSharpCompilation.Create(
                        "Shop",
                        [
                            CSharpSyntaxTree.ParseText("public sealed class Address { public string City { get; set; } = \"\"; } public sealed class Order { public Address Address { get; set; } = new(); }")
                        ],
                        new PlatformReferences(),
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                    ).ToMetadataReference()
                )
            )
        );

    [Theory]
    [InlineData("public abstract record Page { public sealed record Found(Order Order) : Page; }", "Found.Order: Order is stored")]
    [InlineData("public abstract record Page; public abstract record Shown : Page; public sealed record Found(Order Order) : Shown;", "Found.Order: Order is stored")]
    [InlineData("public record Page(int Number); public sealed record Found(Order Order) : Page(1);", "Found.Order: Order is stored")]
    [InlineData("public interface Page { } public sealed record Found(Order Order) : Page;", "Found.Order: Order is stored")]
    [InlineData("public sealed record Page(IAnswer[] Answers); public interface IAnswer { } public sealed record Found(Order Order) : IAnswer;", "Page.Answers.Order: Order is stored")]
    [InlineData("public sealed record Page(Answer<int> Answer); public abstract record Answer<T>; public sealed record Found(Order Order) : Answer<int>;", "Page.Answer.Order: Order is stored")]
    [InlineData("public sealed record Page(Answer<int> Answer); public abstract record Answer<T>; public sealed record Found<T>(T Value, Order Order) : Answer<T>;", "Page.Answer.Order: Order is stored")]
    [InlineData("public sealed class Page { public T Match<T>(System.Func<Order, T> found) => found(new(1)); }", "Page.Match: Order is stored")]
    [InlineData("public sealed class Page { public void Each(System.Action<int, Order[]> show) => show(1, []); }", "Page.Each: Order is stored")]
    [InlineData("public sealed class Page { public static explicit operator Order(Page page) => new(1); }", "Page.op_Explicit: Order is stored")]
    [InlineData("public sealed record Page(Result<Order>.Found Result); public static class Result<T> { public sealed record Found(T Value); }", "Page.Result: Order is stored")]
    public void Rule_ReportsAStoredRecordBehindAnOutcome(string outcome, string crossing) =>
        Assert.Equal(
            [$"'Ordering' lets a stored record cross IUseCase: {crossing}. Copy the values that the caller needs into a record of its own."],
            new ReportedDiagnostics(
                new StoredRecordRule(),
                $$"""
                public interface IUseCase<TWish, TOutcome> { }
                public sealed class Blueprint<T> { }
                public sealed record Order(int Id);
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                {{outcome}}
                public sealed class Ordering : IUseCase<int, Page> { }
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                eluvion.storing_types = Blueprint
                """
            ).Select(diagnostic => diagnostic.GetMessage())
        );

    [Theory]
    [InlineData("public abstract record Answer; public sealed record Page(int Number) : Answer; public sealed record Found(Order Order) : Answer;")]
    [InlineData("public interface IAnswer { } public sealed record Page(int Number) : IAnswer; public sealed record Found(Order Order) : IAnswer;")]
    [InlineData("public interface Page { } namespace Other { public sealed record Found(Order Order) : Page; }")]
    [InlineData("public interface Page { int Id { get; } } public sealed record Kept(int Id) : Page; public sealed class Kepts { public object Stored() => new Blueprint<Kept>(); } public sealed record Found(int Id, Order Order) : Page;")]
    [InlineData("public interface Page { } public sealed class Found(Order order) : Page { public Order Order => order; }")]
    [InlineData("public sealed record Page(Answer<int> Answer); public abstract record Answer<T>; public sealed record Found(Order Order) : Answer<string>;")]
    [InlineData("public sealed class Page { public bool Holds(System.Func<int, Order> find) => find(1).Id > 0; }")]
    public void Rule_PassesWhatOnlyLooksLikeAnOutcome(string outcome) =>
        Assert.Empty(
            new ReportedIds(
                new StoredRecordRule(),
                $$"""
                public interface IUseCase<TWish, TOutcome> { }
                public sealed class Blueprint<T> { }
                public sealed record Order(int Id);
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                public sealed class Ordering : IUseCase<int, Page> { }
                {{outcome}}
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                eluvion.storing_types = Blueprint
                """
            )
        );

    [Theory]
    [InlineData("public IUseCase<int, Order> UseCase(IRun<int, Order> run) => run.UseCase();", "ELV28_StoredRecord")]
    [InlineData("public object UseCase() => new Views().Mapped(id => new Order(id));", "ELV28_StoredRecord")]
    [InlineData("public object UseCase() => new Views().Retried(id => new Order(id));", "ELV28_StoredRecord")]
    [InlineData("public object UseCase() => new Counting().Converted(id => new Order(id));", "ELV28_StoredRecord")]
    [InlineData("public object UseCase(IUseCase<int, Order> inner) => inner.Retrying();", "")]
    [InlineData("public object UseCase(IUseCase<int, Order>[] inner) => First(inner); private static T First<T>(T[] useCases) => useCases[0];", "")]
    [InlineData("public object UseCase() => new Views().Mapped(id => $\"{id}\");", "")]
    [InlineData("public object UseCase(IUseCase<int, Order> inner) => Same(inner).Retrying(); private static IUseCase<int, Order> Same(IUseCase<int, Order> inner) => inner;", "")]
    public void Rule_ReportsACallThatGivesAUseCase(string member, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new StoredRecordRule(),
                    $$"""
                    using System;
                    public interface IUseCase<TWish, TOutcome> { }
                    public interface IRun<TWish, TOutcome> { IUseCase<TWish, TOutcome> UseCase(); }
                    public sealed class Counting : IUseCase<int, int> { }
                    public sealed class AsUseCase<TWish, TOutcome>(object parts) : IUseCase<TWish, TOutcome> { public object Parts() => parts; }
                    public sealed class Views
                    {
                        public IUseCase<int, T> Mapped<T>(Func<int, T> map) => new AsUseCase<int, T>(map);
                        public AsUseCase<int, T> Retried<T>(Func<int, T> map) => new AsUseCase<int, T>(map);
                    }
                    public static class Smarts
                    {
                        public static IUseCase<TWish, TOutcome> Retrying<TWish, TOutcome>(this IUseCase<TWish, TOutcome> inner) => new AsUseCase<TWish, TOutcome>(inner);
                        public static IUseCase<TWish, T> Converted<TWish, TOutcome, T>(this IUseCase<TWish, TOutcome> inner, Func<TOutcome, T> convert) => new AsUseCase<TWish, T>((inner, convert));
                    }
                    public sealed class Blueprint<T> { }
                    public sealed record Order(int Id);
                    public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                    public sealed class Ordering { {{member}} }
                    """,
                    """
                    eluvion.use_case_interfaces = IUseCase
                    eluvion.storing_types = Blueprint
                    """
                )
            )
        );

    [Theory]
    [InlineData("Blueprints.Of<Order>(order => order.Id)")]
    [InlineData("Blueprints.Of((Order order) => order.Id)")]
    [InlineData("Blueprints.All((Order order) => order.Id)")]
    [InlineData("new NumberedBlueprint<Order>()")]
    [InlineData("new Order(1).Stored()")]
    public void Rule_KnowsWhatACallStores(string stored) =>
        Assert.Equal(
            ["ELV28_StoredRecord"],
            new ReportedIds(
                new StoredRecordRule(),
                $$"""
                using System;
                public interface IUseCase<TWish, TOutcome> { }
                public class Blueprint<T> { }
                public sealed class NumberedBlueprint<T> : Blueprint<T> { }
                public static class Blueprints
                {
                    public static Blueprint<T> Of<T>(Func<T, int> id) => new();
                    public static Blueprint<T>[] All<T>(Func<T, int> id) => [];
                    public static Blueprint<T> Stored<T>(this T entity) => new();
                }
                public sealed record Order(int Id);
                public sealed class Shop { public object Stored() => {{stored}}; }
                public sealed class Ordering : IUseCase<int, Order> { }
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                eluvion.storing_types = Blueprint
                """
            )
        );

    [Theory]
    [InlineData("Paged<Line>", "Line is stored as Order.Pages")]
    [InlineData("Paged<View>", "")]
    [InlineData("Cursor", "")]
    [InlineData("Money", "Money is stored as Order.Total")]
    [InlineData("Audit", "Audit is stored as Order.Audit")]
    [InlineData("Seal", "Seal is stored as Letter.Mark")]
    [InlineData("Stamp", "Stamp is stored as Letter.Stamp")]
    public void Rule_TellsAContainerFromWhatItHolds(string outcome, string crossing) =>
        Assert.Equal(
            crossing.Length > 0 ? $"'Ordering' lets a stored record cross IUseCase: {crossing}. Copy the values that the caller needs into a record of its own." : "",
            string.Join(
                ',',
                new ReportedDiagnostics(
                    new StoredRecordRule(),
                    $$"""
                    public interface IUseCase<TWish, TOutcome> { }
                    public sealed class Blueprint<T> { }
                    public sealed record Cursor(string Text);
                    public sealed record Money(int Cents);
                    public sealed record Audit(string Author);
                    public sealed record Seal(string Text);
                    public sealed record Stamp(string Text);
                    public sealed record Paged<T>(T[] Items, Cursor Next);
                    public abstract record Priced<T>(T Price, Audit Audit);
                    public sealed record Line(string Text);
                    public sealed record View(string Text);
                    public sealed record Order(int Id, Paged<Line> Pages, Money Total) : Priced<Money>(Total, new("me"));
                    public abstract record Sealed<T>(T Content, Seal Seal);
                    public sealed record Letter<T>(T Text, Seal Mark, Stamp Stamp) : Sealed<T>(Text, Mark);
                    public sealed class Shop { public object[] Stored() => [new Blueprint<Order>(), new Blueprint<Letter<int>>()]; }
                    public sealed class Ordering : IUseCase<int, {{outcome}}> { }
                    """,
                    """
                    eluvion.use_case_interfaces = IUseCase
                    eluvion.storing_types = Blueprint
                    """
                ).Select(diagnostic => diagnostic.GetMessage())
            )
        );

    [Theory]
    [InlineData("Stamp", "record")]
    [InlineData("Stamped", "record")]
    [InlineData("Stamp", "class")]
    [InlineData("Stamped", "class")]
    public void Rule_KnowsTheBaseAboveAGenericBase(string outcome, string kind) =>
        Assert.Equal(
            ["ELV28_StoredRecord"],
            new ReportedIds(
                new StoredRecordRule(),
                $$"""
                public interface IUseCase<TWish, TOutcome> { }
                public sealed class Blueprint<T> { }
                public sealed record Stamp(string Text);
                public abstract {{kind}} Stamped { public Stamp Stamp { get; set; } = new(""); }
                public abstract {{kind}} Root<T> : Stamped { public T[] Ids { get; set; } = []; }
                public sealed {{kind}} Bill : Root<System.Guid> { public int Total { get; set; } }
                public sealed class Shop { public object Stored() => new Blueprint<Bill>(); }
                public sealed class Ordering : IUseCase<int, {{outcome}}> { }
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                eluvion.storing_types = Blueprint
                """
            )
        );

    [Fact]
    public void Rule_KnowsWhatAGenericRecordOfAListedNamespaceKeeps() =>
        Assert.Equal(
            ["ELV28_StoredRecord"],
            new ReportedIds(
                new StoredRecordRule(),
                """
                namespace Shop.Entities { public sealed record Paged<T>(T[] Items, Shop.Cursor Next); }
                namespace Shop
                {
                    public interface IUseCase<TWish, TOutcome> { }
                    public sealed record Cursor(string Text);
                    public sealed class Ordering : IUseCase<int, Cursor> { }
                }
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                snippers.inner_namespaces = Shop.Entities
                """
            )
        );

    [Theory]
    [InlineData("new Shop.Factory().Clients()", "")]
    [InlineData("new Shop.Factory().Mapped(id => new Shop.Entities.Order(id))", "ELV28_StoredRecord")]
    [InlineData("new Shop.Factory().Mapped(id => id)", "")]
    public void Rule_ReportsALeakOfAnotherProjectOnlyThere(string useCase, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new StoredRecordRule(),
                    [
                        CSharpSyntaxTree.ParseText($$"""public sealed class Page { public object UseCase() => {{useCase}}; }""", path: "Page.cs")
                    ],
                    """
                    eluvion.use_case_interfaces = IUseCase
                    eluvion.stored_namespaces = Shop.Entities
                    build_property.SnippersProjects = Shop
                    """,
                    CSharpCompilation.Create(
                        "Shop",
                        [
                            CSharpSyntaxTree.ParseText(
                                """
                                namespace Shop.Entities { public sealed record Order(int Id); }
                                namespace Shop
                                {
                                    public interface IUseCase<TWish, TOutcome> { }
                                    public sealed class AsUseCase<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                                    public sealed class Factory
                                    {
                                        public IUseCase<int, Entities.Order> Clients() => new AsUseCase<int, Entities.Order>();
                                        public IUseCase<int, T> Mapped<T>(System.Func<int, T> map) => new AsUseCase<int, T>();
                                    }
                                }
                                """
                            )
                        ],
                        new PlatformReferences(),
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                    ).ToMetadataReference()
                )
            )
        );

    [Theory]
    [InlineData("NoSuchOrder", "")]
    [InlineData("Shop.Entities.Order", "ELV28_StoredRecord")]
    public void Rule_PassesWhatABehaviourIsMadeFor(string outcome, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new StoredRecordRule(),
                    $$"""
                    namespace Shop
                    {
                        public interface IUseCase<TWish, TOutcome> { }
                        public abstract class OrdersEnvelope<T>(T answer) { public object Answer() => answer; }
                        public sealed record NoSuchOrder(int Id);
                        public sealed class Ordering : IUseCase<int, {{outcome}}> { }
                    }
                    namespace Shop.Entities
                    {
                        public sealed record Order(int Id);
                        public sealed class FileOrders() : OrdersEnvelope<(Order, NoSuchOrder)>((new(1), new(1)));
                    }
                    """,
                    """
                    eluvion.use_case_interfaces = IUseCase
                    snippers.inner_namespaces = Shop.Entities
                    """
                )
            )
        );

    [Fact]
    public void Message_TellsTwoRecordsOfOneNameApart() =>
        Assert.Contains(
            "IUseCase: Order.Kept: Shop.Entities.Order is stored.",
            new ReportedDiagnostics(
                new StoredRecordRule(),
                """
                namespace Shop.Entities { public sealed record Order(int Id); }
                namespace Shop
                {
                    public interface IUseCase<TWish, TOutcome> { }
                    public sealed record Order(Entities.Order Kept);
                    public sealed class Ordering : IUseCase<int, Order> { }
                }
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                snippers.inner_namespaces = Shop.Entities
                """
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Message_NamesTheInterfaceThatIsCrossed() =>
        Assert.Contains(
            "cross IQuestion:",
            new ReportedDiagnostics(
                new StoredRecordRule(),
                """
                public interface IUseCase<TWish, TOutcome> { }
                public interface IQuestion<TAnswer> { }
                public sealed class Blueprint<T> { }
                public sealed record Order(int Id);
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                public sealed class Ordering : IUseCase<int, int>, IQuestion<Order> { }
                """,
                """
                eluvion.use_case_interfaces = IUseCase, IQuestion
                eluvion.storing_types = Blueprint
                """
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_KnowsANamespaceThatOthersMayName() =>
        Assert.Equal(
            ["ELV28_StoredRecord"],
            new ReportedIds(
                new StoredRecordRule(),
                """
                namespace Shop.Entities { public sealed record Order(int Id); }
                namespace Shop
                {
                    public interface IUseCase<TWish, TOutcome> { }
                    public sealed class Ordering : IUseCase<int, Entities.Order> { }
                }
                """,
                """
                eluvion.use_case_interfaces = IUseCase
                eluvion.stored_namespaces = Shop.Entities
                """
            )
        );

    [Theory]
    [InlineData("OneOf<Page, Storage.Commits.Stale>", "eluvion.stored_namespaces = Storage.Commits", "Stale is stored")]
    [InlineData("OneOf<Page, Storage.Commits.Stale>", "snippers.inner_namespaces = Storage.Commits", "Stale is stored")]
    [InlineData("OneOf<Page, Storage.Commits.Stale>", "eluvion.stored_namespaces = Storage", "Stale is stored")]
    [InlineData("Refused", "eluvion.stored_namespaces = Storage.Commits", "Refused.Reason: Storage.Commits.Stale is stored")]
    [InlineData("OneOf<Page, Storage.Commits.Stale>", "eluvion.stored_namespaces = Storage.Other", "")]
    [InlineData("OneOf<Page, Storage.Key>", "eluvion.stored_namespaces = Storage.Commits", "")]
    [InlineData("OneOf<Page, Storage.Commits.Mood>", "eluvion.stored_namespaces = Storage.Commits", "")]
    public void Rule_ReportsWhatAListedNamespaceOfAPackageHolds(string outcome, string editorConfig, string crossing) =>
        Assert.Equal(
            crossing.Length > 0 ? $"'Ordering' lets a stored record cross IUseCase: {crossing}. Copy the values that the caller needs into a record of its own." : "",
            string.Join(
                ',',
                new ReportedDiagnostics(
                    new StoredRecordRule(),
                    [
                        CSharpSyntaxTree.ParseText(
                            $$"""
                            public interface IUseCase<TWish, TOutcome> { }
                            public sealed class OneOf<T0, T1> { }
                            public sealed record Page(int Number);
                            {{(outcome == "Refused" ? "public sealed record Stale(int Number); public sealed record Refused(Storage.Commits.Stale Reason);" : "")}}
                            public sealed class Ordering : IUseCase<int, {{outcome}}> { }
                            """,
                            path: "Ordering.cs"
                        )
                    ],
                    $"eluvion.use_case_interfaces = IUseCase\n{editorConfig}",
                    CSharpCompilation.Create(
                        "Storage",
                        [
                            CSharpSyntaxTree.ParseText(
                                """
                                namespace Storage { public sealed class Key { } }
                                namespace Storage.Commits { public enum Mood { Glad } public sealed class Stale { public Key Id { get; set; } = new(); } }
                                """
                            )
                        ],
                        new PlatformReferences(),
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                    ).ToMetadataReference()
                ).Select(diagnostic => diagnostic.GetMessage())
            )
        );

    [Theory]
    [InlineData("OneOf<Page, Storage.Commits.Stale>", "Stale", "Stale is stored")]
    [InlineData("OneOf<Page, Storage.Commits.Stale>", "Storage.Commits.Stale", "Stale is stored")]
    [InlineData("OneOf<Page, Storage.Commits.Stale>", "Storage.Other.Stale", "")]
    [InlineData("OneOf<Page, Storage.Commits.Refused>", "Stale", "")]
    [InlineData("Storage.Commits.Log.Entry", "Entry", "Entry is stored")]
    [InlineData("Storage.Commits.Log.Entry", "Storage.Commits.Log.Entry", "Entry is stored")]
    [InlineData("Page", "Page", "Page is stored")]
    [InlineData("Page", "Address", "")]
    [InlineData("Address", "Page", "Address is stored as Page.Home")]
    public void Rule_ReportsAListedNameOfTheCodeOrOfAPackage(string outcome, string stored, string crossing) =>
        Assert.Equal(
            crossing.Length > 0 ? $"'Ordering' lets a stored record cross IUseCase: {crossing}. Copy the values that the caller needs into a record of its own." : "",
            string.Join(
                ',',
                new ReportedDiagnostics(
                    new StoredRecordRule(),
                    [
                        CSharpSyntaxTree.ParseText(
                            $$"""
                            public interface IUseCase<TWish, TOutcome> { }
                            public sealed class OneOf<T0, T1> { }
                            public sealed record Address(string City);
                            {{(stored == "Address" ? "public sealed record Page(int Number);" : "public sealed record Page(Address Home);")}}
                            public sealed class Ordering : IUseCase<int, {{outcome}}> { }
                            """,
                            path: "Ordering.cs"
                        )
                    ],
                    $"eluvion.use_case_interfaces = IUseCase\neluvion.stored_types = {stored}",
                    CSharpCompilation.Create(
                        "Storage",
                        [
                            CSharpSyntaxTree.ParseText(
                                """
                                namespace Storage.Commits
                                {
                                    public sealed class Stale { }
                                    public sealed class Refused { }
                                    public static class Log { public sealed class Entry { } }
                                }
                                """
                            )
                        ],
                        new PlatformReferences(),
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                    ).ToMetadataReference()
                ).Select(diagnostic => diagnostic.GetMessage())
            )
        );

    [Theory]
    [InlineData("Host", "ELV28_StoredRecord")]
    [InlineData("SensorFault", "")]
    public void Rule_LooksIntoARefusal(string reason, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new StoredRecordRule(),
                    $$"""
                    public interface IUseCase<TWish, TOutcome> { }
                    public sealed class Blueprint<T> { }
                    public sealed class OneOf<T0, T1, T2> { }
                    public sealed record Success;
                    public sealed record NotFound;
                    public sealed record Refused<T>(T Reason);
                    public sealed record SensorFault(string Text);
                    public sealed record Host(string Name);
                    public sealed class Shop { public object Stored() => new Blueprint<Host>(); }
                    public sealed class Replacement : IUseCase<int, OneOf<Success, NotFound, Refused<{{reason}}>>> { }
                    """,
                    """
                    eluvion.use_case_interfaces = IUseCase
                    eluvion.storing_types = Blueprint
                    """
                )
            )
        );

    [Theory]
    [InlineData("eluvion.stored_types = Order", "ELV28_StoredRecord")]
    [InlineData("", "")]
    public void Rule_KnowsTheUseCaseOfEluvion(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new StoredRecordRule(),
                    """
                    namespace Eluvion { public interface IUseCase<TWish, TOutcome> { } }
                    namespace Shop
                    {
                        public sealed record Order(int Id);
                        public sealed class Ordering : Eluvion.IUseCase<int, Order> { }
                    }
                    """,
                    editorConfig
                )
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new StoredRecordRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
