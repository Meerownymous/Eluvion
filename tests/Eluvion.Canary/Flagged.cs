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
}
