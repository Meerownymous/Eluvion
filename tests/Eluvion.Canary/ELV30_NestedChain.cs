using Eluvion;
using Eluvion.Craft;
using Eluvion.Seed;

namespace Breaches.ELV30_NestedChain;

public sealed class Greeting
{
    public ISeed<string> Nested(ISeed<string> seed, ICraft<string, string> craft) =>
        seed.Branch(() => true, craft.Branch(() => true, craft, craft), craft);
}
