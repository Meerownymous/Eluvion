namespace Eluvion.Reversible;

/// <summary>The reversals a running section has noted, latest last.</summary>
internal sealed class Ledger
{
    private readonly List<Func<Task>> noted = [];

    /// <summary>Notes the given reversal as the latest one.</summary>
    public void Note(Func<Task> reversal) => noted.Add(reversal);

    /// <summary>The noted reversals, latest first.</summary>
    public IEnumerable<Func<Task>> Mirrored()
    {
        for (var at = noted.Count - 1; at >= 0; at--)
            yield return noted[at];
    }
}
