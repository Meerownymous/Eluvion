namespace Eluvion.Pictures;

/// <summary>An async sequence, written as what it holds in the plural, as they come: Timelines, as they come.</summary>
public sealed class ArrivalLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
        new ClassLabel(AsyncSequenceOrEmpty)
            .Written(value)
            .Where(sequence => sequence.Length > 0)
            .SelectMany(
                new PluralLabel(
                    new HeldLabel(new VerbatimTextLabel())
                ).Written
            ).Select(items => $"{items}, as they come");

    private static string AsyncSequenceOrEmpty(Type made) =>
        // The interface names its item where the class itself does not: IAsyncEnumerable`1[Post].
        string.Concat(
            made.GetInterfaces()
                .Where(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IAsyncEnumerable<>))
                .Select(contract => contract.ToString())
                .Take(1)
        );
}
