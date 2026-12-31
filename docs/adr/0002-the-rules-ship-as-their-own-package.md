# The rules ship as their own package

## Decision

The rules about a chain and a use case ship as two packages, made of one project:

| Package | A broken rule |
| --- | --- |
| `Eluvion.Snippers.Harsh` | fails the build |
| `Eluvion.Snippers.Tolerant` | is a warning |

They replace `Eluvion.Rules`. Every id ends in the name of its rule, so `ELV1` is now
`ELV1_ChainBool`. The general C# rules are in [Snippers](https://github.com/Meerownymous/Snippers), which has the same
two packages.

`ELV14_SmartRun` lets `.Yield(…)` answer each case of a `OneOf` outcome.

## Why

An agent works around written advice, but it stops at a diagnostic. If `dotnet add package Eluvion` turned a green
build red, its user would learn `NoWarn` for good.

A project chooses the severity with the package, so it has no list of ids that every new rule makes longer.

`.Yield(…)` is `.Answered(…).Yield()`, so one call turns an outcome into its reply.

## Consequences

- `Eluvion.Rules` 0.3.0 stays on NuGet. A project removes it, removes its three lines in the `.editorconfig`, renames the
  ids in its pragmas and adds one of the new packages. Next to `Eluvion.Rules`, they stop the build with `ELV901_PackageChoice`.
- NuGet keeps each released version, so a rule that reports too much stays in the projects that installed it.
- An analyzer fails silently if it uses a newer Roslyn than the SDK. So `tests/Eluvion.Canary` breaks every rule, and
  `scripts/package-check` builds it with both packages.

## Rejected

- The rules inside `Eluvion`: the .NET 9 SDK ignores `ExcludeAssets="analyzers"`.
- The rules about use cases in Snippers: they need the interface and the wish of Eluvion.
- One package with severities in the `.editorconfig`: each new rule needs a new line.
