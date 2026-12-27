# A smart makes an object of its name

## Decision

Each smart of Eluvion makes one new object, whose class begins with the name of the smart: `.Craft(…)` on a seed is a
`CraftSeed`. The class wears an envelope and hands it the chain that the smart wrote before.

`SeedEnvelope` and `FlowEnvelope` hand `Craft`, `Effect`, `Trigger` and `Opened` to what they wrap, as `SectionEnvelope`
does.

## Why

We want every part of a chain to have a class that we can find, test and swap. A smart that calls `origin.Craft(…)`
hides that part in static code.

We do not want a recorded run to lose the steps behind such an object. An envelope that built the next link on itself
would drop the extending of
[ADR 0006](0006-an-extending-decorates-the-seed-of-a-chain.md).

## Consequences

- STRICT1025 holds the build to it.
- One `CraftOrElseSection` serves the 36 overloads for a craft with another case, and one the 36 for an exception.
- `.Yield(…)` runs the chain and gives a `Task`, so it stays an exception.
- Each smart makes one object more.
- An envelope made of a function starts anew: the steps behind it go unrecorded.
- A step composed by a smart is recorded under its new class: `EffectAfterCraft`, where `CraftLink` stood.
- `CraftedSeed` is the bare link of two steps and drops the extending. `CraftSeed` calls `origin.Craft(…)` and keeps it.

## Rejected

- An option in Strictify that lets a smart call `Craft`: the part stays without a class.
- Participles as names, such as `BranchedFlow`: the search from the smart to its class ends nowhere.
