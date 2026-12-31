# Each step takes the token of its run

## Decision

`Yield`, `Act`, `Fire` and `Outcome` take a `CancellationToken cancel` as their last, optional parameter. Each link of
a chain passes it to the next step.

Before a step starts, the chain checks the token. If it is cancelled, the caller gets an `OperationCanceledException`.

Where a class takes an async function of the value, it also takes one with the token. If a method fits both, C# picks
the one with the token.

## Why

If a user closes the page, the server shouldn't keep working.

A token belongs to one run. A step serves many runs, so it can't keep the token.

## Consequences

- A step that ignores the token runs to its end, and the chain stops after it. This also holds for the last step of a
  use case, so its write may stay.
- If a step fails in a cancelled run, a use case throws the `OperationCanceledException` with the failure inside.
- A reversible section takes its writes back if the run is cancelled inside it. The reversals get no token.
- A cancelled run has no further attempt, no fallback and no case made from a failure.
- A class that implements an interface of a step itself must add the parameter.

## Rejected

- An `AsyncLocal` with the token: static state, as in [ADR 0006](0006-an-extending-decorates-the-seed-of-a-chain.md).
- The token in the constructor of a use case: a new one for each run.
- A second method with the token on each interface: a class that forgets it ignores the token unnoticed.
