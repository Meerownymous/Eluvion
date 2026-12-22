namespace Eluvion.Pictures;

/// <summary>An async sequence, written as what it holds in the plural, as they come: Timelines, as they come.</summary>
public sealed class ArrivalLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new ClassLabel(AsyncSequence)
            .Written(value)
            .Where(sequence => sequence.Length > 0)
            .SelectMany(
                new PluralLabel(
                    new HeldLabel(new VerbatimTextLabel())
                ).Written
            ).Select(items => $"{items}, as they come");

    // the async sequence that the class is, which names its item where the class itself does not, a struct as well as a
    // class: IAsyncEnumerable`1[Post]; nothing where the class is no async sequence
    private static string AsyncSequence(Type made) =>
        string.Concat(
            made.GetInterfaces()
                .Where(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IAsyncEnumerable<>))
                .Select(contract => contract.ToString())
                .Take(1)
        );
}
