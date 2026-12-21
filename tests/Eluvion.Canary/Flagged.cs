namespace Eluvion.Canary;

// Every rule the analyzer gains gets a breach in this project, and the CI step gains its id.
/// <summary>The breaches of every rule that speaks in an ordinary class, one for each rule.</summary>
public sealed class Flagged
{
    /// <summary>ELV1.</summary>
    public ISeed<bool> Checked(ISeed<bool> given) => given;

    /// <summary>ELV4.</summary>
    public ISeed<string> Branched(bool flag, ISeed<string> seed, ICraft<string, string> craft) =>
        flag ? seed.Craft(craft) : seed;

    /// <summary>ELV15.</summary>
    public string Casted(object given) => (string)given;

    /// <summary>ELV16.</summary>
    public bool Inspected(object given) => given is string;

    /// <summary>ELV17.</summary>
    public string Coalesced(string? given) => given ?? "none";

    /// <summary>ELV18.</summary>
    public string Forgiven(string? given) => given!;

    /// <summary>ELV20.</summary>
    public int Unlevelled() => Math.Max(
        1,
        2);

    /// <summary>ELV21.</summary>
    public int Chained(int[] numbers) =>
        numbers.Where(number => number > 0).Distinct()
            .Count();

    /// <summary>ELV22.</summary>
    public int Conditioned(bool empty) =>
        empty ? 0
            : 1;

    /// <summary>ELV23.</summary>
    public int Arrowed()
        => 1;

    /// <summary>ELV24.</summary>
    public int Crowded(int[] numbers) =>
        numbers.Distinct().Count();
}
