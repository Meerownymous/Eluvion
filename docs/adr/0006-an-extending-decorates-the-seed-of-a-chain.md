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
passage for each deed.

A part that a seed, section or flow opens is an `IOpening`, with one member:

```csharp
TOpened Opened(TOrigin origin, IExtending extending);
```

`ISeed`, `ISection` and `IFlow` call it with themselves and their extending.

## Why

We want no static state, and nobody should write a use case for its test. Recording is one thing a chain may do to
steps.

## Consequences

- An unrecorded run contains no recording code.
- A class that implements `ISeed`, `ISection` or `IFlow` has an `Opened`, which returns
  `opening.Opened(this, new Unextending())`.
- A bridge, such as `CraftLink` or `Effected`, is recorded as one step.
- The steps after `Drained`, `FirstSpawned`, `LastSpawned` and both forms of `Spread` stay extended.
- `Pictured(…)` records the outcome of the use case itself.

## Rejected

- An `AsyncLocal` that each envelope reads: static state, and a step without an envelope isn't seen.
- The recording in the constructors: every step and every chain would need it.
- A `Recorded` member on every interface: each step would carry the recording.
- Rewriting the chains before a recorded build: this misses a chain built across methods.
- Type tests on the seed: they miss a foreign seed.
- `Plain` and `Recorded` on `IOpening`: each further form would add a member.
