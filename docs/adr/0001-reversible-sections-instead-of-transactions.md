# A chain takes its writes back in a reversible section

## Decision

A chain takes its writes back in a **Reversible** section. An `Effect` inside it may carry a **Reversal**, or
`Kept<T>` where its write stays. Where a step fails, the reversals from the start of the section through that step
run backwards. The writes are real meanwhile, and a reversal can fail on its own.

`new AsReversible<T>(…)` builds a section as an object at a `Craft` position. `seed.Reversible(…)` … `.Settled()`
builds it in the chain.

## Why

We do not want a chain to leave its first write standing where its third write throws.

We want a name that promises no more than that.

We want a nested section to keep its shape, and the object spelling nests in its syntax.

## Consequences

- A reversal tolerates having nothing to take back, for the failing step's own reversal runs too.
- A section needs an `IEffect<ReversalFailure<T>>`, the one place that hears of a failed reversal. The unwind goes on,
  and the original exception leaves the section.
- A finished section is an `ICraft<TIn, TOut>`, so it scopes per value in a `Flow` and nests. A section around
  a fan-out is unsupported.

## Rejected

- `Transaction` or `Atomic`: both promise atomicity. `Saga` would be jargon beside `Spread` and `Drained`.
- The chain spelling alone: a formatter flattens chained calls. Amended by
  [ADR 0005](0005-a-use-case-writes-its-sections-flat.md).
- Triggers held to the end: a `Trigger` would mean two things, and its logs would vanish on failure.
- A section that absorbs a failure: the type of the next step would depend on the run.
