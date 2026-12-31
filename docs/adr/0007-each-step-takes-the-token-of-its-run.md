# Each step takes the token of its run

## Decision

`Yield`, `Act`, `Fire` and `Outcome` take a `CancellationToken cancel` as their last, optional parameter. Each link of
a chain passes it to the next step.

Before a step starts, the chain checks the token. If it is cancelled, the caller gets an `OperationCanceledException`.

A class that takes an async function has a second form for a function with the token.

## Why

If a user closes the page, the server shouldn't keep working on a long query.

A token belongs to one run. A step serves many runs, so it can't keep the token.

## Consequences

- A step that ignores the token runs to its end, and the chain stops after it. This also holds for the last step, so a
  write may stay although the caller gets the exception.
- A reversible section takes its writes back if the run is cancelled inside it. The reversals get no token, so they run
  to their end.
- A cancelled run has no further attempt, no fallback and no case made from a failure.
- A class that implements an interface of a step itself must add the parameter. An envelope already has it.
- `Drained`, `FirstSpawned` and `LastSpawned` lose the token in their constructors.

## Rejected

- An `AsyncLocal` with the token: static state, as in [ADR 0003](0003-a-watched-run-reaches-its-steps-unasked.md).
- The token in the constructor of a use case: you would build a new one for each run.
- A second method with the token on each interface: a class that forgets it ignores the token unnoticed.
