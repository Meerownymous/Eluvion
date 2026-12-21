namespace Eluvion.Pictures;

/// <summary>An async sequence, written as what it holds in the plural, as they come: Timelines, as they come.</summary>
public sealed class ArrivalLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<IAsyncEnumerable<object>>()
            .SelectMany(
                new PluralLabel(
                    new HeldLabel(new ClassLabel(AsyncSequence))
                ).Written
            ).Select(items => $"{items}, as they come");

    // the async sequence that the class is, which names its item where the class itself does not: IAsyncEnumerable`1[Post]
    private static string AsyncSequence(Type made) =>
        made.GetInterfaces()
            .First(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IAsyncEnumerable<>))
            .ToString();
}
