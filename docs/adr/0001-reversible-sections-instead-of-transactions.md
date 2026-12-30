# A chain takes its writes back in a reversible section

## Decision

A chain takes its writes back in a **Reversible** section. An `Effect` inside it may have a **Reversal**, or `Kept<T>`
if its write stays. If a step fails, the reversals run backwards from that step to the start of the section. The
writes are real meanwhile, and a reversal can fail.

`new AsReversible<T>(…)` builds a section as an object that you use as a `Craft`. `seed.Reversible(…)` …
`.Settled()` builds it in the chain.

## Why

If the third write of a chain throws, the first one would stay behind.

The name should promise no more than taking writes back.

A nested section should keep its shape, and the object spelling nests in its syntax.

## Consequences

- A reversal must cope with having nothing to take back, because the failing step's own reversal runs too.
- A section needs an `IEffect<ReversalFailure<T>>`. Only this effect hears about a failed reversal. The
  others still run, and the original exception leaves the section.
- A finished section is an `ICraft<TIn, TOut>`, so it nests, and in a `Flow` it covers one value at a time. A section
  around a fan-out is unsupported.

## Rejected

- `Transaction` or `Atomic`: both promise atomicity. `Saga` would be jargon next to `Spread` and `Drained`.
- Only the chain spelling: a formatter flattens chained calls. Amended by
  [ADR 0005](0005-a-use-case-writes-its-sections-flat.md).
- Triggers held to the end: a `Trigger` would mean two things, and its logs would be lost on failure.
- A section that absorbs a failure: the type of the next step would depend on the run.
