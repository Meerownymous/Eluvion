# A watched run reaches its steps unasked

Superseded by [ADR 0006](0006-a-watched-run-decorates-the-seed-of-its-chain.md): a watched run decorates the seed of its chain.

## Decision

`Watched<T>` wraps a seed and hands a watch, an `IEffect<Passage>`, every deed of the run. A deed is what a craft took
and yielded, what an effect acted on, a trigger, a spawned value or a throw. The envelopes note it, so every step that
wears one is seen.

The watch reaches the envelopes through `Watching`, an `AsyncLocal` that `Watched<T>` sets. It is the one state in
the library that no constructor hands over.

## Why

We do not want a use case written for its test. A chain is written once, without a watch. A test that wants to see the
run wraps the seed.

## Consequences

- A picture, a log or an assertion on the order of deeds is built from the passages.
- An unwatched run reads the `AsyncLocal` once per step and finds null.
- A step written as a bare lambda wears no envelope and is not seen.
- Five links implement their interface themselves: `CraftLink`, `Effected`, `Triggered`, `Unchanged` and
  `TriggerLink`. An envelope would note each as a step of its own, so `.editorconfig` switches `STRICT1020` off for
  their files.

## Rejected

- A watch handed through every constructor: every step and every chain would carry it.
- A rewrite of the chains before a watched build: a chain built across methods escapes it.
- Noting at the links: they are many, and the envelopes are where an application's steps stand.
