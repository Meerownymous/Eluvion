using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Those of the given calls of a chain that add a ring; a bracket such as Reversible or Settled adds none.</summary>
public sealed class RingCalls(IEnumerable<MemberCall> calls, IMap<string, Func<MemberCall, Ring>> rings) : EnumerableEnvelope<MemberCall>(
    calls.AsFiltered(call =>
        rings.Keys()
            .Contains(call.Name)
    )
);
