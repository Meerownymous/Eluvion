# The rules ship as their own package

## Decision

The rules about a chain, `ELV1`, `ELV4` and `ELV14`, ship as **`Eluvion.Rules`**, each a warning that
`.editorconfig` raises to `error`. The general C# rules, `ELV15` to `ELV18` and `ELV20` to `ELV24` among them, moved
to [Strictify](https://github.com/Meerownymous/Strictify) as STRICT rules.

`ELV14` lets `.Yield(…)` answer each case of a `OneOf` outcome.

## Why

We want the hurdle where use cases are written, mostly outside this repository. Their writer is often an agent, which
routes around prose and stops at a diagnostic.

We do not want `dotnet add package Eluvion` to turn a green build red, for its user would learn `NoWarn` for good.

We want each general rule in one place, for other projects follow it too.

We want the edge that turns an outcome into its reply to say it in one call: `.Yield(…)` is `.Answered(…).Yield()`.
A chain handed on says `.Answered(…)`.

## Consequences

- `Eluvion.Rules` is a public package id. NuGet keeps each released version, so a rule that flags too much
  stays in the projects that took it.
- The package is a `DevelopmentDependency`, so each repository opts in.
- An analyzer on a newer Roslyn than the SDK's fails silently. CI expects `tests/Eluvion.Canary`, which breaks
  every rule, to fail.

## Rejected

- The rules inside `Eluvion`: a rule of syntax reports on older code, and the .NET 9 SDK ignores
  `ExcludeAssets="analyzers"`.
- An analyzer for this repository alone: it misses its reader.
- Severity in the descriptor: no directory can lower it.
- A violation CI writes into `src/Eluvion`: an interrupted run leaves it in the package.
