using Microsoft.CodeAnalysis;
using Eluvion.Snippers.Records;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class ForeignRecordRuleTests
{
    [Theory]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Address> { public sealed record Wish(int Id); }""", """'Ordering' returns 'Address', which is declared elsewhere. Nest a record in 'Ordering' for what it returns.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Address, int> {  }""", """'Ordering' takes 'Address', which is declared elsewhere. Nest a record 'Wish' in 'Ordering' for what it takes.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Request, int> { public sealed record Request(int Id); }""", """'Ordering' takes 'Request', which has another name than 'Wish'. Rename it.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, OneOf<Address[], NoSuchShop>> { public sealed record Wish(int Id); }""", """'Ordering' returns 'Address', which is declared elsewhere. Nest a record in 'Ordering' for what it returns. In a union, the result is the first case.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Ordering.Wish.Row> { public sealed record Wish(int Id) { public sealed record Row(int Id); } }""", """'Ordering' returns 'Row', which is declared elsewhere. Nest a record in 'Ordering' for what it returns.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id);public sealed record Placed(int Id); } public sealed class Counting : IUseCase<Ordering.Wish, int> { }""", """'Counting' takes 'Wish', which belongs to 'Ordering'. Nest a record 'Wish' in 'Counting' for what it takes. A decorator with the same input and outcome takes 'Ordering' in its constructor instead.""")]
    [InlineData("""public sealed class All : IUseCase<ValueTuple, All.Device[]> { public sealed record Device(int Id); } public sealed class Muted : IUseCase<ValueTuple, All.Device[]> { }""", """'Muted' returns 'Device', which belongs to 'All'. Nest a record in 'Muted' for what it returns. A decorator with the same input and outcome takes 'All' in its constructor instead.""")]
    [InlineData("""public sealed class ById : IUseCase<Guid, ById.Page> { public sealed record Page(int Id); } public sealed class ByWard : IUseCase<Guid, ById.Page> { }""", """'ByWard' returns 'Page', which belongs to 'ById'. Nest a record in 'ByWard' for what it returns. A decorator with the same input and outcome takes 'ById' in its constructor instead.""")]
    [InlineData("""public sealed class ById : IUseCase<Guid, ById.Page> { public sealed record Page(int Id); } public sealed class ByWard(ById inner) : IUseCase<string, ById.Page> { public object Inner() => inner; }""", """'ByWard' returns 'Page', which belongs to 'ById'. Nest a record in 'ByWard' for what it returns. A decorator with the same input and outcome takes 'ById' in its constructor instead.""")]
    [InlineData("""public abstract record Answer; public sealed record Found(int Id) : Answer; public sealed class Ordering : IUseCase<int, Answer> { }""", """'Ordering' returns 'Answer', which is declared elsewhere. Nest a record in 'Ordering' for what it returns.""")]
    [InlineData("""public record Named(int Id); public sealed record Titled() : Named(1); public sealed class Ordering : IUseCase<int, Titled> { }""", """'Ordering' returns 'Titled', which is declared elsewhere. Nest a record in 'Ordering' for what it returns.""")]
    [InlineData("""public interface IPlacing : IUseCase<int, Address> { } public sealed class Placing : IPlacing { }""", """'IPlacing' returns 'Address', which is declared elsewhere. Nest a record in 'IPlacing' for what it returns.""")]
    [InlineData("""public abstract class OrderingEnvelope : IUseCase<int, Address> { } public sealed class Ordering : OrderingEnvelope { }""", """'OrderingEnvelope' returns 'Address', which is declared elsewhere. Nest a record in 'OrderingEnvelope' for what it returns.""")]
    [InlineData("""public sealed class Ordering : IUseCase<int, OneOf<NoSuchShop, Ordering.Placed>> { public sealed record Placed(int Id); }""", """'Ordering' returns 'NoSuchShop', which is declared elsewhere. Nest a record in 'Ordering' for what it returns. In a union, the result is the first case.""")]
    [InlineData("""public sealed class Ordering : IUseCase<int, (Address, Address)> { }""", """'Ordering' returns 'Address', which is declared elsewhere. Nest a record in 'Ordering' for what it returns.""")]
    [InlineData("""public struct Ordering : IUseCase<int, Address> { }""", """'Ordering' returns 'Address', which is declared elsewhere. Nest a record in 'Ordering' for what it returns.""")]
    [InlineData("""public sealed class Ordering : ITelling<Address> { }""", """'Ordering' takes 'Address', which is declared elsewhere. Nest a record 'Wish' in 'Ordering' for what it takes.""")]
    [InlineData("""public sealed class Ordering : IActing<int, Address, int> { }""", """'Ordering' takes 'Address', which is declared elsewhere. Nest a record 'Wish' in 'Ordering' for what it takes.""")]
    [InlineData("""public abstract class Shapes { public sealed record Row(int Id); } public sealed class Billing : Shapes, IUseCase<int, Shapes.Row> { }""", """'Billing' returns 'Row', which is declared elsewhere. Nest a record in 'Billing' for what it returns.""")]
    [InlineData("""public sealed record Receipt(int Id); public sealed class Ordering : IUseCase<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id); public sealed record Placed(int Id); } public sealed class Billing(IUseCase<Ordering.Wish, Ordering.Placed> inner) : IUseCase<Ordering.Wish, Receipt> { public object Inner() => inner; }""", """'Billing' takes 'Wish', which belongs to 'Ordering'. Nest a record 'Wish' in 'Billing' for what it takes. A decorator with the same input and outcome takes 'Ordering' in its constructor instead. | 'Billing' returns 'Receipt', which is declared elsewhere. Nest a record in 'Billing' for what it returns.""")]
    [InlineData("""public sealed class Ordering(int number) : IUseCase<Ordering.Wish, int> { public int Number() => number; public sealed record Wish(int Id); } public sealed class Audited(int number) : IUseCase<Ordering.Wish, int> { public object Inner() => new Ordering(number); }""", """'Audited' takes 'Wish', which belongs to 'Ordering'. Nest a record 'Wish' in 'Audited' for what it takes. A decorator with the same input and outcome takes 'Ordering' in its constructor instead.""")]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, int> { public sealed record Wish(int Id); } public interface IBilling : IUseCase<Ordering.Wish, int> { }""", """'IBilling' takes 'Wish', which belongs to 'Ordering'. Nest a record 'Wish' in 'IBilling' for what it takes.""")]
    public void Rule_ReportsTheMistake(string snippet, string message) =>
        Assert.Equal(
            message,
            string.Join(
                " | ",
                new ReportedDiagnostics(
                    new ForeignRecordRule(),
                    $$"""
                    using System;
                    using System.Threading.Tasks;
                    using Eluvion;
                    using OneOf;
                    namespace OneOf { public readonly struct OneOf<T0, T1> { } public readonly struct OneOf<T0, T1, T2> { } }
                    namespace Eluvion { public interface IUseCase<TWish, TOutcome> { } }
                    public abstract class UseCaseEnvelope<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                    public abstract class UseCaseEnvelope<TOutcome> : IUseCase<ValueTuple, TOutcome> { }
                    public enum Mood { Glad }
                    public interface ITelling<in TWish> { }
                    public interface IActing<TActor, TWish, TOutcome> { }
                    public sealed class Result<T0, T1> { }
                    public sealed record Refused<T>(T Reason);
                    public sealed record NoSuchShop(string Name);
                    public sealed record Deleted;
                    public sealed record Listed<T>(T[] Items, Cursor Next);
                    public sealed record Cursor(string Text);
                    public sealed record Address(string City);
                    {{snippet}}
                    """,
                    """
                    eluvion.use_case_interfaces = ITelling, IActing
                    eluvion.union_types = Result
                    """
                ).Select(diagnostic => diagnostic.GetMessage())
            )
        );

    [Theory]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id);public sealed record Placed(int Id); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, OneOf<Ordering.Placed[], NoSuchShop>> { public sealed record Wish(int Id);public sealed record Placed(int Id); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Task<OneOf<Ordering.Placed, NoSuchShop, Deleted>>> { public sealed record Wish(int Id);public sealed record Placed(int Id); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Guid, TimeSpan> {  }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<ValueTuple, Mood> {  }""")]
    [InlineData("""public sealed class Health : UseCaseEnvelope<OneOf<Health.Full, NoSuchShop>> { public sealed record Full(int Bytes); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Deleted> { public sealed record Wish(int Id); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Listed<Ordering.Placed>> { public sealed record Wish(int Id);public sealed record Placed(int Id); }""")]
    [InlineData("""public sealed class Retrying<TWish, TOutcome> : IUseCase<TWish, TOutcome> { public sealed record Attempt(int Number); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, OneOf<Ordering.Placed, NoSuchShop>> { public sealed record Wish(int Id);public sealed record Placed(int Id); } public sealed class Audited(IUseCase<Ordering.Wish, OneOf<Ordering.Placed, NoSuchShop>> inner) : IUseCase<Ordering.Wish, OneOf<Ordering.Placed, Deleted>> { public object Inner() => inner; }""")]
    [InlineData("""public abstract class OrderingEnvelope : IUseCase<OrderingEnvelope.Wish, int> { public sealed record Wish(int Id); } public sealed class Ordering : OrderingEnvelope { }""")]
    [InlineData("""public sealed class Ordering<T> : IUseCase<Ordering<T>.Wish, Ordering<T>.Placed> { public sealed record Wish(T Id); public sealed record Placed(T Id); }""")]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, OneOf<Ordering.Placed, SoldOut>[]> { public sealed record Wish(int Id); public sealed record Placed(int Id); }public sealed record SoldOut(string Title); """)]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, System.Collections.Generic.IAsyncEnumerable<OneOf<Ordering.Placed, SoldOut>>> { public sealed record Wish(int Id); public sealed record Placed(int Id); }public sealed record SoldOut(string Title); """)]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id); public sealed record Placed(OneOf<Guid, SoldOut>[] Results); }public sealed record SoldOut(string Title); """)]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, Result<Ordering.Placed, SoldOut>> { public sealed record Wish(int Id); public sealed record Placed(int Id); }public sealed record SoldOut(string Title); """)]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, OneOf<Deleted, NoSuchShop, Refused<SensorFault>>> { public sealed record Wish(int Id); }public sealed record SensorFault(string Text);""")]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Speed, int> { public enum Speed { Fast } }""")]
    [InlineData("""public sealed class Ordering : IUseCase<(Ordering.Speed, Ordering.Wish), int> { public sealed record Wish(int Id); public enum Speed { Fast } }""")]
    [InlineData("""public abstract class Base<T> : IUseCase<Base<T>.Wish, T> { public sealed record Wish(int Id); } public sealed class Sub : Base<Sub.Row> { public sealed record Row(int Id); }""")]
    [InlineData("""public abstract class Base<T> : IUseCase<Base<T>.Wish, T> { public sealed record Wish(int Id); } public sealed class Sub : Base<OneOf<Sub.Row, SoldOut>> { public sealed record Row(int Id); } public sealed record SoldOut(string Title); """)]
    [InlineData("""public sealed class Ordering : IActing<Address, Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id); public sealed record Placed(int Id); }""")]
    [InlineData("""public sealed class Ordering : ITelling<Ordering.Wish> { public sealed record Wish(int Id); }""")]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, Ordering.Answer> { public sealed record Wish(int Id); public abstract record Answer { public sealed record Found(int Id) : Answer; } }""")]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id); public sealed record Placed(int Id); } public sealed class Audited(Func<int, IUseCase<Ordering.Wish, Ordering.Placed>> inner) : IUseCase<Ordering.Wish, Ordering.Placed> { public object Inner() => inner; }""")]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, OneOf<Ordering.Placed, NoSuchShop>> { public sealed record Wish(int Id); public sealed record Placed(int Id); } public sealed class Audited(Ordering inner) : IUseCase<Ordering.Wish, OneOf<Ordering.Placed, Deleted>> { public object Inner() => inner; }""")]
    [InlineData("""public interface IPlacing : IUseCase<IPlacing.Wish, IPlacing.Placed> { public sealed record Wish(int Id); public sealed record Placed(int Id); } public sealed class Placing : IPlacing { }""")]
    public void Rule_PassesWhatFollowsTheForm(string snippet) =>
        Assert.Empty(
            new ReportedIds(
                new ForeignRecordRule(),
                $$"""
                using System;
                using System.Threading.Tasks;
                using Eluvion;
                using OneOf;
                namespace OneOf { public readonly struct OneOf<T0, T1> { } public readonly struct OneOf<T0, T1, T2> { } }
                namespace Eluvion { public interface IUseCase<TWish, TOutcome> { } }
                public abstract class UseCaseEnvelope<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                public abstract class UseCaseEnvelope<TOutcome> : IUseCase<ValueTuple, TOutcome> { }
                public enum Mood { Glad }
                public interface ITelling<in TWish> { }
                public interface IActing<TActor, TWish, TOutcome> { }
                public sealed class Result<T0, T1> { }
                public sealed record Refused<T>(T Reason);
                public sealed record NoSuchShop(string Name);
                public sealed record Deleted;
                public sealed record Listed<T>(T[] Items, Cursor Next);
                public sealed record Cursor(string Text);
                public sealed record Address(string City);
                {{snippet}}
                """,
                """
                eluvion.use_case_interfaces = ITelling, IActing
                eluvion.union_types = Result
                """
            )
        );

    [Fact]
    public void Rule_PassesATestProject() =>
        Assert.Empty(
            new ReportedIds(
                new ForeignRecordRule(),
                """
                using System;
                using System.Threading.Tasks;
                using Eluvion;
                using OneOf;
                namespace OneOf { public readonly struct OneOf<T0, T1> { } public readonly struct OneOf<T0, T1, T2> { } }
                namespace Eluvion { public interface IUseCase<TWish, TOutcome> { } }
                public abstract class UseCaseEnvelope<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                public abstract class UseCaseEnvelope<TOutcome> : IUseCase<ValueTuple, TOutcome> { }
                public enum Mood { Glad }
                public interface ITelling<in TWish> { }
                public interface IActing<TActor, TWish, TOutcome> { }
                public sealed class Result<T0, T1> { }
                public sealed record Refused<T>(T Reason);
                public sealed record NoSuchShop(string Name);
                public sealed record Deleted;
                public sealed record Listed<T>(T[] Items, Cursor Next);
                public sealed record Cursor(string Text);
                public sealed record Address(string City);
                public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Address> { public sealed record Wish(int Id); }
                """,
                "build_property.IsTestProject = true"
            )
        );

    [Fact]
    public void Rule_PassesAnUnlistedInterface() =>
        Assert.Empty(
            new ReportedIds(
                new ForeignRecordRule(),
                """
                using System;
                using System.Threading.Tasks;
                using Shop;
                using OneOf;
                namespace OneOf { public readonly struct OneOf<T0, T1> { } public readonly struct OneOf<T0, T1, T2> { } }
                namespace Shop { public interface IUseCase<TWish, TOutcome> { } }
                public abstract class UseCaseEnvelope<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                public abstract class UseCaseEnvelope<TOutcome> : IUseCase<ValueTuple, TOutcome> { }
                public enum Mood { Glad }
                public interface ITelling<in TWish> { }
                public interface IActing<TActor, TWish, TOutcome> { }
                public sealed class Result<T0, T1> { }
                public sealed record Refused<T>(T Reason);
                public sealed record NoSuchShop(string Name);
                public sealed record Deleted;
                public sealed record Listed<T>(T[] Items, Cursor Next);
                public sealed record Cursor(string Text);
                public sealed record Address(string City);
                public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Address> { public sealed record Wish(int Id); }
                """
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new ForeignRecordRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
