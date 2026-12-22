using Eluvion.Seed;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The CraftSwitches of three postings whose value a call changes: right behind its first steps, behind an effect and behind a trigger.</summary>
public sealed class ChangedValueSwitches(string ahead, string changing) : SeedEnvelope<IEnumerable<string?>>(
    new AsSeed<IEnumerable<string?>>(async () =>
    {
        var switches = new List<string?>();
        foreach (var between in new[] { "", ".Effect(_ => { })", ".Trigger(new Noticed())" })
        {
            switches.AddRange(
                await new PostingSwitch($"{ahead}{between}{changing}")
                    .Yield()
            );
        }
        return switches;
    })
);
