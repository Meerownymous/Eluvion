# A project's agents learn Eluvion from a template

## Decision

`dotnet new eluvion-agents`, from the package `Eluvion.Templates`, writes an `AGENTS.md` of about one page into a
project. It says how a step is chosen and named, how a refusal is written, and which namespace holds which type.

Its section on `Eluvion.Rules` reads `Status: not asked yet.`, so the agent asks the user once. It notes the answer
there.

## Why

We want an agent in a project of others to design a good use case from the package and its docs alone. The agent reads
`AGENTS.md` first in every session.

We want the user to choose whether the rules fail their build
([ADR 0002](0002-the-rules-ship-as-their-own-package.md)). We do not want each session to ask again, so the answer
stays in that file.

## Consequences

- Every C# block of the file stands in `examples/Orders`, and a test holds it there.
- `scripts/template-check`, the job `template` in CI, builds a project started from the packed template, with and
  without the rules at `error`.
- A project with an `AGENTS.md` of its own writes this one with `--output docs/eluvion`, for `dotnet new` writes over
  no file.
- A tag publishes `Eluvion.Templates` once `PROJECTS_TO_PACK` names it.

## Rejected

- A symbol `--rules` at `dotnet new`: the agent often runs it and would answer for the user.
- A marker file: a second place to read.
- A `CLAUDE.md` beside it: a second file that `dotnet new` refuses in a project that has one.
- The id `Eluvion.Agents`: a project template would need a second package.
- The advice inside the package of Eluvion: agents seldom open the package cache.

## Measured

Apia gives its projects the same kind of file. There, a table of namespaces cut the names the compiler could not find
from 81 to 19 ([Apia's ADR 0063](https://github.com/Meerownymous/Apia/blob/main/docs/adr/0063-a-project-starts-from-a-template.md)).
