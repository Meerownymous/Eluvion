# A watched run reaches its steps unasked

`Watched<T>` wraps a seed and hands a watch, an `IEffect<Passage>`, every deed the steps of the
run do: what a craft took and yielded, what an effect acted on, that a trigger fired, every value
a flow spawned, and what a step threw. The envelopes note it, and every step that wears one is
seen: an application's own steps, and `Spread`, `Matching`, `Drained`, `Validated`, `AtLeast` and
`FromJson` of the library.

The watch reaches the envelopes through `Watching`, an `AsyncLocal` the yield of `Watched<T>`
sets. It is the one state in the library that no constructor hands over. A chain is written once,
in the application, without a watch; a test or a tool that wants to see the run wraps the seed,
and the chain stays as it was written. Handing the watch through the constructors would put a
parameter on every step of every use case for a concern that only a test has.

An `AsyncLocal` answers null where no run is watched. `Watching` asks for the watch with `is { }`,
and an unwatched run goes on without one.

## Considered Options

- **A watch handed through every constructor.** Rejected: every step and every chain would
  carry it, and every use case would be written for its test.
- **Rewriting the chains of an application before a watched build.** Rejected: a chain built
  across several methods or classes escapes a rewrite, and the rewrite has to follow every
  smart the library gains.
- **Noting at the links rather than at the envelopes.** Rejected: the links are many, and the
  envelopes are where the steps of an application stand. A step written as a bare lambda is not
  seen, and that is the price.

Five links implement their interface themselves and note no passage: `CraftLink`, `Effected`,
`Triggered`, `Unchanged` and `TriggerLink`. An envelope would note each of them as a step of its
own. `.editorconfig` switches `STRICT1020` off for their files.

## Consequences

- A run is seen from the outside, in the tests the application already has: a visualisation, a
  log or an assertion on the order of deeds is built from the passages.
- An unwatched run reads the `AsyncLocal` once per step and runs as before.
- A watch acts outside the watch, so a watch built on an envelope does not note itself.
