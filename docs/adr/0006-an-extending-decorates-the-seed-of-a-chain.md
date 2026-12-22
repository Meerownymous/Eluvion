# An extending decorates the seed of a chain

## Decision

`useCase.Extended(extending)` hands the chain of a use case an `ExtendedSeed`. The extended seed passes each step through the
`IExtending`. It answers an extended seed, section or flow again.

`IExtending` has one member for each kind of step:

```csharp
ICraft<TIn, TOut> Extended<TIn, TOut>(ICraft<TIn, TOut> craft);
IEffect<T> Extended<T>(IEffect<T> effect);
ITrigger Extended(ITrigger trigger);
IFlow<T> Extended<T>(IFlow<T> flow);
```

`Unextending` answers each step unchanged. `RecordedSteps` wraps each step in a decorator that hands an `IRecording` a
passage for each deed. `TimedSteps`, `RetriedSteps` and `LoggedSteps` would be further forms.

A part that a seed, a section or a flow opens comes as an `IOpening`, with one member:

```csharp
TOpened Opened(TOrigin origin, IExtending extending);
```

`ISeed`, `ISection` and `IFlow` hand it themselves and their extending.

This supersedes [ADR 0003](0003-a-watched-run-reaches-its-steps-unasked.md).

## Why

We want no static state, and no use case written for its test. Recording is one thing a chain may do to its steps.

## Consequences

- An unrecorded run holds no recording code.
- A class that implements `ISeed`, `ISection` or `IFlow` adds `Opened`, a break for a seed of 0.2.0. It answers
  `opening.Opened(this, new Unextending())`.
- `Passage.Step` is a type.
- A bridge, such as `CraftLink` or `Effected`, is recorded as one step. A use case is a flat chain and needs no bridge.
- The steps behind `Drained`, `FirstSpawned`, `LastSpawned` and either `Spread` stay extended.
- `Pictured(…)` records the outcome of the use case itself.

## Rejected

- `Watching`, an `AsyncLocal` the envelopes read: static state.
- A `Watched` member on every interface: each step would carry the watch.
- Type tests on the seed: a foreign seed escapes them.
- `Plain` and `Watched` on `IOpening`: each further form would add a member.
