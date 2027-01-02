# A chain takes its writes back in a reversible section

## Decision

A chain takes its writes back in a **Reversible** section. An `Effect` inside it may have a **Reversal**, or `Kept<T>`
if its write stays. If a step fails, the reversals run backwards from that step to the start of the section. The writes
are real meanwhile, and a reversal can fail.

A use case writes the section flat in its chain, from `.Reversible(…)` to `.Settled()`:

```csharp
.Reversible(failureBucket)
.Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
.Settled()
```

`new AsReversible<T>(…)` builds a section as an object, for parts of the library that take a craft.

## Why

If the third write of a chain throws, the first one would stay behind.

You should find every write of a use case in its chain, next to its reversal.

## Consequences

- A reversal must cope with having nothing to take back, because the failing step's own reversal runs too.
- A section needs an `IEffect<ReversalFailure<T>>`. Only this effect hears about a failed reversal.
- If a write needs a value, a craft before it provides that value.
- A section around a fan-out is unsupported.

## Rejected

- `Transaction` or `Atomic`: both promise atomicity. `Saga` would be jargon next to `Spread` and `Drained`.
- A section in its own craft, such as `BookedOrder`: its writes would be missing from the chain and from its pictures.
- Triggers held to the end: a `Trigger` would mean two things, and its logs would be lost on failure.
- A section that absorbs a failure: the type of the next step would depend on the run.
