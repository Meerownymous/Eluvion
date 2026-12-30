namespace Eluvion.Pictures;

/// <summary>Label for an async sequence that names its items in the plural: Timelines, as they come.</summary>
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
        string.Concat(
            made.GetInterfaces()
                .Where(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IAsyncEnumerable<>))
                .Select(contract => contract.ToString())
                .Take(1)
        );
}
