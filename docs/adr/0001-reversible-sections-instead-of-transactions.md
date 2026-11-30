# Reversible sections instead of transactions

A chain that writes through several `Effect`s leaves earlier writes standing when a later
step throws, and Eluvion had no answer for it. We add a **Reversible** section: an `Effect`
inside it may carry a **Reversal**, and when a step fails, the reversals from the start of
the section up to and including that step run in reverse order. This is compensation, not
atomicity — the writes are real and visible while the section runs, and a reversal can fail
on its own. The name says so, which is why `Transaction` was rejected.

A section is built as an object and enters the chain at a `Craft` position. Opening and closing
it through extensions on the chain itself is the second spelling we settled on; it is not built
yet, and both are meant to produce the same object.

## Considered Options

- **`Transaction` / `Atomic` as the name.** Rejected: both promise atomicity and isolation
  that the mechanism cannot deliver, and a name that over-promises stops the reader thinking.
  `Saga` is the precise term but would be the only piece of enterprise jargon beside `Spread`,
  `Drained`, `Cases` and `Unchanged`.
- **Offering only the chain spelling** — `seed.Reversible(…)` … `.Settled()` as peers of the
  surrounding links. Rejected as the only option, on formatting grounds: there the nesting
  exists solely as hand-written indentation, and a formatter that normalises chained calls
  flattens it into one list, taking the readability the section exists for. `dotnet format`
  leaves it alone, ReSharper's chained-call alignment does not. The object spelling has no such
  exposure, because its hierarchy is either syntax — the builder sits inside the argument list
  of `Craft` — or a name. Both are offered; the object one is what long or nested sections
  should use.
- **Holding triggers until the section ends.** Rejected: it would make `Trigger` mean one thing
  inside the section and another outside, and it reorders logs away from execution order and
  drops them entirely on failure — exactly when they are needed. Announcements that should only
  fire if the section held are placed *after* the section instead, so position expresses intent,
  as it does everywhere else in the library.
- **Absorbing failures, so the chain continues past a section that was taken back.** Rejected:
  an absorbing section cannot change the value's type, because the type of the next step would
  then depend on the runtime outcome. It would be a second, differently-shaped thing sharing
  one name.
- **A separate NuGet package.** Rejected: Eluvion has no release yet, and splitting packages
  before the first one ships optimises for a problem that does not exist.

## Consequences

- A **Reversal** must tolerate having nothing to take back. The failing step's own reversal runs
  too, because a step that wrote half its work and then threw is precisely the case worth
  cleaning up, so reversals have to be idempotent. This cannot be enforced by a signature.
- Building a section requires an `IEffect<ReversalFailure<T>>`. A failed reversal never stops
  the unwind and never changes which exception propagates — the original always does — so the
  handler is the only route by which the failure can be reported, and there is no overload
  without it.
- Reversal is optional per effect. A step with no reversal stays, and `Kept<T>` states that
  in the chain where it matters.
- Two spellings mean two builder interfaces, because `Settled()` can only have one return
  type: `ICraft<TOrigin, T>` for the object, `ISeed<T>` for the chain. Only the interface is
  doubled — the chain variant forwards every building method to the object one and closes with
  `origin.Craft(section.Settled())`.
- `Trigger` is a smart on both rather than a member of either, which keeps them at four methods
  like `ISeed`, `ICraft`, `IEffect`, `ITrigger` and `IFlow`. It can sit outside because a
  trigger in a section carries no reversal and no special meaning — `AsEffect(ITrigger)` already
  turns it into the effect it is. `Settled()` cannot be moved out the same way: an extension
  would reach the accumulated section only through a getter.
- Because a finished section is an `ICraft<TIn, TOut>`, it drops into a `Flow` unchanged, where
  it scopes per value: the values already spawned stand, and the failing one is taken back.
  Placing a section *around* a fan-out is what remains unsupported, since that would need
  `Spread`, `Drained`, `FirstOf` and `LastOf` to exist inside the section as well.
- For the same reason a section can be placed inside another section. Nesting is therefore
  possible rather than prevented, and it behaves exactly like the flat equivalent: the inner
  section unwinds its own reversals and rethrows, then the outer unwinds the rest. It buys
  nothing, because absorbing failures was rejected above.
