namespace Eluvion.Canary;

/// <summary>
/// One breach per enforced rule, so a build that succeeds here proves the analyzer is silent.
/// Every rule the analyzer gains gets a method, and the CI step gains a line that looks for its id.
/// </summary>
public sealed class Flagged
{
    /// <summary>ELV15.</summary>
    public string Casted(object given) => (string)given;

    /// <summary>ELV16.</summary>
    public bool Inspected(object given) => given is string;

    /// <summary>ELV17.</summary>
    public string Coalesced(string? given) => given ?? "none";

    /// <summary>ELV18.</summary>
    public string Forgiven(string? given) => given!;
}
