using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Tonga;

namespace Eluvion.Pictures.Tests;

/// <summary>CraftSwitches of three postings with a call that changes the value: right after the first steps, after an effect and after a trigger.</summary>
public sealed class CraftSwitchesBehindChange(string ahead, string changing, IScalar<Compilation> eluvion) : SeedEnvelope<IEnumerable<string>>(
    new AsSeed<IEnumerable<string>>(async () =>
    {
        var switches = new List<string>();
        foreach (var between in new[] { "", ".Effect(_ => { })", ".Trigger(new Noticed())" })
        {
            switches.AddRange(
                await new CraftSwitchBehind($"{ahead}{between}{changing}", eluvion)
                    .Yield()
            );
        }
        return switches;
    })
);
