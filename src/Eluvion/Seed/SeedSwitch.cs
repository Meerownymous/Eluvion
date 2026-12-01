using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Seed;

/// <summary>A seed whose value comes from the first case whose condition holds.</summary>
public sealed class SeedSwitch<TSeed>(IEnumerable<(Func<bool> condition, ISeed<TSeed> seed)> cases) : SeedEnvelope<TSeed>(() =>
    cases.FirstOne(
        cse => cse.condition(),
        new InvalidOperationException("No matching case found")
    ).Value().seed
)
{
    /// <summary>A seed selecting the first case whose condition holds, from the given seeds.</summary>
    public SeedSwitch(params (Func<bool> condition, ISeed<TSeed> seed)[] cases) : this(
        // the map is what widens the array to the enumerable the primary takes; this(cases) would be this ctor
        cases.AsMapped(c => (c.condition, c.seed))
    )
    { }

    /// <summary>A seed selecting the first case whose condition holds, from the given factories.</summary>
    public SeedSwitch(params (Func<bool> condition, Func<TSeed> value)[] cases) : this(
        cases.AsMapped(c => (c.condition, new AsSeed<TSeed>(c.value)))
    )
    { }

    /// <summary>A seed selecting the first case whose condition holds, from the given scalars.</summary>
    public SeedSwitch(params (Func<bool> condition, IScalar<TSeed> value)[] cases) : this(
        cases.AsMapped(c => (c.condition, new AsSeed<TSeed>(c.value)))
    )
    { }

    /// <summary>A seed selecting the first case whose condition holds, from the given AsSeed instances.</summary>
    public SeedSwitch(IEnumerable<(Func<bool> condition, AsSeed<TSeed> seed)> cases) : this(
        cases.AsMapped<(Func<bool> condition, AsSeed<TSeed> seed), (Func<bool> condition, ISeed<TSeed> seed)>(
            c => (c.condition, c.seed)
        )
    )
    { }
}
