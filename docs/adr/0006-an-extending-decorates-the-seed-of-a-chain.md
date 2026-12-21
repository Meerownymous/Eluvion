# A watched run decorates the seed of its chain

## Decision

A use case takes its wish as a seed, in `Outcome(ISeed<TWish> wish)`, and hands it to its one chain.
`useCase.Watched(recording)` wraps a use case in `WatchedUseCase`, which hands its chain a `WatchedSeed`. The watched
seed wraps each step it is handed in a watching decorator and answers a watched seed, section or flow again. Each
decorator hands the `IRecording` a passage for what its step did, and the use case records its own outcome or throw.

A part that a seed or a section opens, such as `VerifiedAgainst(…)` or `Reversible(…)`, comes as an `IOpening`.
`ISeed` and `ISection` gain one member for it:

```csharp
TOpened Opened<TOpened>(IOpening<ISeed<T>, TOpened> opening);
```

A plain seed answers `opening.Plain(this)`, and a watched one `opening.Watched(origin, recording)`.

This supersedes [ADR 0003](0003-a-watched-run-reaches-its-steps-unasked.md).

## Why

We want no static state, and no use case written for its test. The watch now travels by composition, as every other
part does.

## Consequences

- An unwatched run holds no watching code, and the envelopes note nothing.
- A class of 0.2.0 that implements `ISeed` or `ISection` adds `Opened`, answering `opening.Plain(this)`.
- `Passage.Step` is the type of the step.
- A step that a smart builds inside, such as the identity of a verified section, is recorded as `AsCraft`.
- A flow has no `Opened`, so the steps behind `Drained`, `FirstOf` and `LastOf` run unwatched.

## Rejected

- `Watching`, an `AsyncLocal` the envelopes read: static state.
- A `Watched` member on every interface: each step would carry the watch.
- Type tests on the seed: a seed of another library would escape them.
