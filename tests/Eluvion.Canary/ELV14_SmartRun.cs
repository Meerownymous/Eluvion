using System.Threading.Tasks;
using Eluvion;

namespace Breaches.ELV14_SmartRun;

public static class SeedSmarts
{
    public static Task<string> Ran(this ISeed<string> seed) => seed.Yield();
}
