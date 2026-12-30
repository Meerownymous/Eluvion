# The rules ship as their own package

## Decision

The rules about a chain, `ELV1`, `ELV4` and `ELV14`, ship as **`Eluvion.Rules`**. Each is a warning that
`.editorconfig` raises to `error`. The general C# rules, among them `ELV15` to `ELV18` and `ELV20` to `ELV24`, moved
to [Snippers](https://github.com/Meerownymous/Snippers) as SNIP rules.

`ELV14` lets `.Yield(…)` answer each case of a `OneOf` outcome.

## Why

Most use cases are written outside this repository, often by an agent. An agent works around written advice, but it
stops at a diagnostic.

If `dotnet add package Eluvion` turned a green build red, its user would learn `NoWarn` for good.

Other projects follow the general rules too, so each rule needs one place.

One call should turn an outcome into its reply: `.Yield(…)` is `.Answered(…).Yield()`. If you pass the chain on, you
use `.Answered(…)`.

## Consequences

- `Eluvion.Rules` is a public package id. NuGet keeps each released version, so a rule that flags too much stays in
  the projects that installed it.
- The package is a `DevelopmentDependency`, so each repository opts in.
- An analyzer fails silently if it uses a newer Roslyn than the SDK. So `tests/Eluvion.Canary` breaks every rule, and
  CI expects it to fail.

## Rejected

- The rules inside `Eluvion`: a syntax rule also reports older code, and the .NET 9 SDK ignores
  `ExcludeAssets="analyzers"`.
- An analyzer only for this repository: it wouldn't reach those writers.
- Severity in the descriptor: no directory can lower it.
- A violation that CI writes into `src/Eluvion`: an interrupted run leaves it in the package.
