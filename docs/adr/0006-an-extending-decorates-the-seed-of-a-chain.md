# An extending decorates the seed of a chain

## Decision

`useCase.Extended(extending)` gives the chain of a use case an `ExtendedSeed`. It passes each step through the
`IExtending` and returns an extended seed again.

`IExtending` has one member for each kind of step:

```csharp
ICraft<TIn, TOut> Extended<TIn, TOut>(ICraft<TIn, TOut> craft);
IEffect<T> Extended<T>(IEffect<T> effect);
ITrigger Extended(ITrigger trigger);
IFlow<T> Extended<T>(IFlow<T> flow);
```

`Unextending` returns each step unchanged. `RecordedSteps` wraps each step in a decorator that gives an `IRecording` a
passage for each deed. `TimedSteps` would be another form.

A part that a seed, section or flow opens is an `IOpening`, with one member:

```csharp
TOpened Opened(TOrigin origin, IExtending extending);
```

`ISeed`, `ISection` and `IFlow` call it with themselves and their extending.

This supersedes [ADR 0003](0003-a-watched-run-reaches-its-steps-unasked.md).

## Why

We want no static state, and nobody should write a use case for its test. Recording is one thing a chain may do to
steps.

## Consequences

- An unrecorded run contains no recording code.
- A class that implements `ISeed`, `ISection` or `IFlow` must add `Opened`, so a seed for 0.2.0 breaks. `Opened`
  returns `opening.Opened(this, new Unextending())`.
- `Passage.Step` is text, a breaking change for 0.3.0.
- A bridge, such as `CraftLink` or `Effected`, is recorded as one step. A use case is a flat chain and needs none.
- The steps after `Drained`, `FirstSpawned`, `LastSpawned` and both forms of `Spread` stay extended.
- `Pictured(…)` records the outcome of the use case itself.

## Rejected

- `Watching`, an `AsyncLocal` that the envelopes read: static state.
- A `Watched` member on every interface: each step would carry the watch.
- Type tests on the seed: they miss a foreign seed.
- `Plain` and `Watched` on `IOpening`: each further form would add a member.
