# A use case can be watched without changing its chain

Superseded by [ADR 0006](0006-an-extending-decorates-the-seed-of-a-chain.md): an extending decorates the seed of a
chain.

## Decision

`Watched<T>` wraps a seed and passes every deed of the run to a watch, an `IEffect<Passage>`. A deed is what a craft
took and yielded, what an effect acted on, a trigger, a spawned value or a throw. The envelopes report the deeds, so
the watch sees every step that is built on an envelope.

The envelopes find the watch through `Watching`, an `AsyncLocal` that `Watched<T>` sets. It is the only state in the
library that isn't passed through a constructor.

## Why

Nobody should write a use case for its test. You write a chain once, without a watch. If a test wants to see the run,
it wraps the seed.

## Consequences

- Passages are enough to build a picture, a log or an assertion on the order of deeds.
- An unwatched run reads the `AsyncLocal` once per step and finds null.
- A step written as a bare lambda has no envelope, so it isn't seen.
- Five links implement their interface themselves: `CraftLink`, `Effected`, `Triggered`, `Unchanged` and `TriggerLink`.
  An envelope would report each as a step of its own, so `.editorconfig` switches `SNIP1020_Envelope` off for their files.

## Rejected

- A watch passed through every constructor: every step and every chain would need it.
- Rewriting the chains before a watched build: this misses a chain built across methods.
- Reporting in the links: there are many, and the steps of an app are built on envelopes.
