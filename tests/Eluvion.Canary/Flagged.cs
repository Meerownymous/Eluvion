namespace Eluvion.Canary;

// When you add a rule to the analyzer, add a violation of it to this project and its id to the CI step.
/// <summary>One violation of each rule that applies to ordinary classes.</summary>
public sealed class Flagged
{
    /// <summary>ELV1.</summary>
    public ISeed<bool> Checked(ISeed<bool> given) => given;

    /// <summary>ELV4.</summary>
    public ISeed<string> Branched(bool flag, ISeed<string> seed, ICraft<string, string> craft) =>
        flag ? seed.Craft(craft) : seed;
}
