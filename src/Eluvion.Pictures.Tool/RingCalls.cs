using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Calls of a chain that add a ring, which leaves out brackets such as Reversible or Settled.</summary>
public sealed class RingCalls(IEnumerable<MemberCall> calls, IMap<string, Func<MemberCall, Ring>> rings) : EnumerableEnvelope<MemberCall>(
    calls.AsFiltered(call =>
        rings.Keys()
            .Contains(call.Name)
    )
);
