using Microsoft.CodeAnalysis;
using Eluvion.Snippers.Records;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class ScatteredPartRuleTests
{
    [Theory]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(Address Home); }""", """'Wish' contains 'Address' in Wish.Home, which is declared outside of it. Nest a record in 'Wish' with the values that this part needs.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, OneOf<Ordering.Placed, NoSuchShop>> { public sealed record Wish(int Id);public sealed record Placed(OneOf<Address, int>[] Homes); }""", """'Placed' contains 'Address' in Placed.Homes, which is declared outside of it. Nest a record in 'Placed' with the values that this part needs.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id);public sealed record Placed(Placed.Line[] Lines) { public sealed record Line(Address Home); } }""", """'Placed' contains 'Address' in Line.Home, which is declared outside of it. Nest a record in 'Placed' with the values that this part needs.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id);public sealed record Placed(Wish Wish); }""", """'Placed' contains 'Wish' in Placed.Wish, which is declared outside of it. Nest a record in 'Placed' with the values that this part needs.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(Listed<Address> Homes); }""", """'Wish' contains 'Address' in Wish.Homes, which is declared outside of it. Nest a record in 'Wish' with the values that this part needs.""")]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id); public sealed record Placed(OneOf<Address, SoldOut>[] Results); }public sealed record SoldOut(string Title); """, """'Placed' contains 'Address' in Placed.Results, which is declared outside of it. Nest a record in 'Placed' with the values that this part needs.""")]
    [InlineData("""public sealed class Ordering : IUseCase<Ordering.Wish, Ordering.Wish> { public sealed record Wish(Address Home); }""", """'Wish' contains 'Address' in Wish.Home, which is declared outside of it. Nest a record in 'Wish' with the values that this part needs.""")]
    [InlineData("""public interface IPlacing : IUseCase<Placing.Wish, int> { } public sealed class Placing : IPlacing { public sealed record Wish(Address Home); }""", """'Wish' contains 'Address' in Wish.Home, which is declared outside of it. Nest a record in 'Wish' with the values that this part needs.""")]
    public void Rule_ReportsTheMistake(string snippet, string message) =>
        Assert.Equal(
            message,
            string.Join(
                " | ",
                new ReportedDiagnostics(
                    new ScatteredPartRule(),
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
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id);public sealed record Placed(Placed.Line[] Lines) { public sealed record Line(Line.Item Item1, Mood Mood) { public sealed record Item(int Id); } } }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(Listed<Mood> Moods, Guid Id, OneOf<int, string> Text, Deleted Mark); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(int Id) { private Address Home { get; } = new(""); } }""")]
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
                new ScatteredPartRule(),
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
                new ScatteredPartRule(),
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
                public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(Address Home); }
                """,
                "build_property.IsTestProject = true"
            )
        );

    [Fact]
    public void Rule_PassesAnUnlistedInterface() =>
        Assert.Empty(
            new ReportedIds(
                new ScatteredPartRule(),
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
                public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(Address Home); }
                """
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new ScatteredPartRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
