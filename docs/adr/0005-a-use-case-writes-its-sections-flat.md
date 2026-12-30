# A use case writes its sections flat in its chain

## Decision

A use case is one chain on `UseCaseEnvelope`. Each call in it is on its own line, and all calls are at the same level,
including those of a section. A reversible section opens on a verified section and closes with `.Settled()`:

```csharp
.Reversible(failureBucket)
.Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
.Settled()
```

The chain starts with the seed of the wish and a craft such as `WishAsOrder`. Since
[ADR 0006](0006-an-extending-decorates-the-seed-of-a-chain.md), `UseCaseEnvelope` gives the chain that seed.

[ADR 0001](0001-reversible-sections-instead-of-transactions.md) rejected the chain spelling. This decision takes that
back.

## Why

You should find every write of a use case in its chain, next to its reversal. When a craft such as `BookedOrder`
contained the section, its writes were missing from the chain and from its pictures.

`.Reversible(…)` and `.Settled()` mark where a section starts and ends. So nothing gets lost if a formatter aligns the
calls.

## Consequences

- If a write needs a value, a craft before it provides that value. For example, the post ids are read before a timeline
  is deleted.
- `AsReversible` and `Effected` stay, for parts of the library that take a craft.
- `eluvion-pictures` draws the section from its `Reversible` to its `Settled`.
- The effect that hears about a failed reversal is named `failureBucket`.

## Rejected

- A section in its own craft: its writes would no longer be in the chain.
- A seed class for each wish, such as `WishedOrder`: each one only wraps a record.
- `.Effect(…)` with both arguments on one line: SNIP2005_StepLine puts each of them on its own line.
