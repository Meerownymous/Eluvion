# The rules ship as their own package

## Decision

The rules about a chain, `ELV1`, `ELV4` and `ELV14`, ship as **`Eluvion.Rules`**. The general C# rules come from
[Strictify](https://github.com/Meerownymous/Strictify).

Each rule warns, and a line of `.editorconfig` raises it to `error`.

## Why

We want the hurdle where use cases are written, mostly outside this repository. Their writer is often an agent, which
routes around prose and stops at a diagnostic.

We do not want `dotnet add package Eluvion` to turn a green build red. Its user would learn `NoWarn` for good.

We want a general rule changed in one place, for other projects follow it too.

## Consequences

- `Eluvion.Rules` is a public package id, published with `Eluvion`.
- The package is a `DevelopmentDependency`, so each repository opts in for itself.
- This repository holds the three ids at `error` in every project but `src/Eluvion.Rules`, which cannot
  analyze itself.
- An analyzer on a newer Roslyn than the SDK's fails silently. `tests/Eluvion.Canary` breaks every rule, and
  CI expects its build to fail.
- Every project here takes `Strictify.Harsh` privately. AGENTS.md names each exception.
- `ELV14` lets `.Yield(…)` answer each case of a `OneOf` ([why](../design-rules.md#a-smart-only-wraps)).

## Rejected

- The rules inside `Eluvion`: a rule of syntax alone reports on older code, and the .NET 9 SDK ignores
  `ExcludeAssets="analyzers"`. A `.globalconfig` at `error` turns the build red on the install.
- An analyzer for this repository alone: it misses its reader.
- Severity in the descriptor: no directory can lower it.
- A violation CI writes into `src/Eluvion`: an interrupted run leaves it in the packed project.
