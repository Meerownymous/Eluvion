# A use case writes its sections flat in its chain

## Decision

A use case is one chain on `UseCaseEnvelope`. Each call of it stands on a line of its own at one level, the calls of a
section included. A reversible section opens on a verified section and closes with `.Settled()`:

```csharp
).Reversible(failureBucket)
.Effect(
    new ReservedPieces(stock),
    new ReleasedPieces(stock)
).Settled()
```

The chain starts with the seed of the wish and a craft such as `WishAsOrder`. Since
[ADR 0006](0006-a-watched-run-decorates-the-seed-of-its-chain.md), `UseCaseEnvelope` hands the chain that seed.

This takes back the rejection of the chain spelling in
[ADR 0001](0001-reversible-sections-instead-of-transactions.md).

## Why

We want a reader to find every write of a use case in its chain, next to its reversal. A craft such as `BookedOrder`
held the section and hid its writes from the chain and from its pictures.

`.Reversible(…)` and `.Settled()` mark where a section starts and ends. A formatter that aligns the calls then takes
nothing away.

## Consequences

- A value that a write needs comes from a craft ahead of it, as the post ids read before a timeline goes.
- `AsReversible` and `Effected` stay for a part of the library that takes a craft.
- `eluvion-pictures` draws the section from its `Reversible` to its `Settled`.
- The effect that hears of a failed reversal is named `failureBucket`.

## Rejected

- A section in a craft of its own: its writes leave the chain.
- A seed class for each wish, such as `WishedOrder`: each one only wraps a record.
- `.Effect(…)` with both arguments on one line: STRICT2005 breaks them onto lines of their own.
