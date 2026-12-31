using Eluvion;

namespace Breaches.ELV4_BranchedChain;

public sealed class Greeting
{
    public ISeed<string> Branched(bool flag, ISeed<string> seed, ICraft<string, string> craft) =>
        flag ? seed.Craft(craft) : seed;
}
