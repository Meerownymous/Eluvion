# A project's agents learn Eluvion from a template

## Decision

`dotnet new eluvion-agents`, from the package `Eluvion.Templates`, writes an `AGENTS.md` of about one page into a
project. It says how to choose and name a step, how to write a refusal, and which namespace has which type.

Its section on `Eluvion.Snippers` starts with `Status: not asked yet.`, so the agent asks the user once. It writes the
answer in the same place.

## Why

An agent in someone else's project should be able to design a good use case from the package and its docs alone. It
reads `AGENTS.md` first in every session.

The user should choose whether the rules fail their build
([their package decides](../design-rules.md#the-build-holds-the-rules)). Without the answer in that file, each session
would ask again.

## Consequences

- Every C# block of the file is also in `examples/Orders`, and a test checks that.
- `scripts/template-check`, the job `template` in CI, creates a project from the packed template. It builds the project
  with and without `Eluvion.Snippers.Harsh`.
- `dotnet new` overwrites no file. A project that already has an `AGENTS.md` writes this one with
  `--output docs/eluvion`.
- A tag publishes `Eluvion.Templates` only after the job `template` passes.

## Rejected

- An option `--rules` for `dotnet new`: the agent often runs the command and would answer for the user.
- A marker file: a second place to read.
- A `CLAUDE.md` next to it: `dotnet new` refuses this second file if a project already has one.
- The id `Eluvion.Agents`: a project template would need a second package.
- The advice inside the Eluvion package: agents seldom open the package cache.

## Measured

Apia gives its projects the same kind of file. There, the compiler could not find 81 of the names that were used. With
a table of namespaces, it was 19
([Apia's ADR 0063](https://github.com/Meerownymous/Apia/blob/main/docs/adr/0063-a-project-starts-from-a-template.md)).
