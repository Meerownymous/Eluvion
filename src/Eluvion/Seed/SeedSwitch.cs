using Tonga.Enumerable;

namespace Eluvion.Seed;

/// <summary>A seed whose value comes from the first case whose condition holds.</summary>
public sealed class SeedSwitch<TSeed>(IEnumerable<(Func<bool> holds, ISeed<TSeed> seed)> cases) : SeedEnvelope<TSeed>(() =>
    cases.FirstOne(
        cse => cse.holds(),
        new InvalidOperationException("No matching case found")
    ).Value().seed
)
{
    /// <summary>A seed selecting the first case whose condition holds, from the given seeds.</summary>
    public SeedSwitch(params (Func<bool> holds, ISeed<TSeed> seed)[] cases) : this(
        // the map is what widens the array to the enumerable the primary takes; this(cases) would be this ctor
        cases.AsMapped(c => (c.holds, c.seed))
    )
    { }

    /// <summary>A seed selecting the first case whose condition holds, from the given functions.</summary>
    public SeedSwitch(params (Func<bool> holds, Func<TSeed> value)[] cases) : this(
        cases.AsMapped(c => (c.holds, new AsSeed<TSeed>(c.value)))
    )
    { }

    /// <summary>A seed selecting the first case whose condition holds, from the given AsSeed instances.</summary>
    public SeedSwitch(IEnumerable<(Func<bool> holds, AsSeed<TSeed> seed)> cases) : this(
        cases.AsMapped<(Func<bool> holds, AsSeed<TSeed> seed), (Func<bool> holds, ISeed<TSeed> seed)>(
            c => (c.holds, c.seed)
        )
    )
    { }

    /// <summary>A seed selecting the first case whose condition holds, from the given values.</summary>
    public SeedSwitch(params (Func<bool> holds, TSeed value)[] cases) : this(
        cases.AsMapped(c => (c.holds, new AsSeed<TSeed>(c.value)))
    )
    { }
}
