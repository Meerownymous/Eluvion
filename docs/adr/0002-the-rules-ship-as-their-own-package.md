# The rules ship as their own package

## Decision

The rules about a chain and a use case ship as two packages, made of one project:

| Package | A broken rule |
| --- | --- |
| `Eluvion.Snippers.Harsh` | fails the build |
| `Eluvion.Snippers.Tolerant` | is a warning |

They replace `Eluvion.Rules`, and `ELV1`, `ELV4` and `ELV14` keep their ids. The general C# rules are in
[Snippers](https://github.com/Meerownymous/Snippers), which has the same two packages.

`ELV14` lets `.Yield(…)` answer each case of a `OneOf` outcome.

## Why

An agent works around written advice, but it stops at a diagnostic. If `dotnet add package Eluvion` turned a green
build red, its user would learn `NoWarn` for good.

A project chooses the severity with the package, so it has no list of ids that every new rule makes longer.

`.Yield(…)` is `.Answered(…).Yield()`, so one call turns an outcome into its reply.

## Consequences

- `Eluvion.Rules` 0.3.0 stays on NuGet. A project removes it and its three lines in the `.editorconfig`, and adds one
  of the new packages. Next to `Eluvion.Rules`, they stop the build with `ELV901`.
- NuGet keeps each released version, so a rule that reports too much stays in the projects that installed it.
- An analyzer fails silently if it uses a newer Roslyn than the SDK. So `tests/Eluvion.Canary` breaks every rule, and
  `scripts/package-check` builds it with both packages.

## Rejected

- The rules inside `Eluvion`: the .NET 9 SDK ignores `ExcludeAssets="analyzers"`.
- The rules about use cases in Snippers: they need the interface and the wish of Eluvion.
- One package with severities in the `.editorconfig`: each new rule needs a new line.
