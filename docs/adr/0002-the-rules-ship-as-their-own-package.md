# The rules ship as their own package

The design rules that a compiler can decide live in `src/Eluvion.Rules` and are published as
**`Eluvion.Rules`**, a package of its own. A project that writes use cases installs it and gets
the rules; a project that installs `Eluvion` gets the library and nothing else.

`Eluvion.Rules` holds the rules about a chain alone: `ELV1`, `ELV4` and `ELV14`. The general C#
rules come from [Strictify](https://github.com/Meerownymous/Strictify), a package of its own. Other
projects of ours follow them too, and we want one place to change a rule.

The point of the rules is the hurdle, and the hurdle is wanted where use cases are written —
which is mostly not this repository. A rule that only holds here would miss its reader. The
reader is an agent, and an agent routes around prose; a diagnostic it cannot route around is
the whole mechanism.

Severity is not in the analyzer. Every rule arrives as a warning, and raising an id to `error`
is a line of `.editorconfig` in the repository that wants the wall — here, and in any project
that installs the package.

## Considered Options

- **Shipping the rules inside the `Eluvion` package.** Rejected. At the time of this
  decision the rules also banned `??` and `!`, today `STRICT1023` and `STRICT1024`. Both read the
  syntax alone, so they report on every file they see, including code older than the reference to
  Eluvion. `dotnet add package Eluvion` would then report an existing `??` that has nothing to do
  with a chain. The per-reference way out does not work either:
  `ExcludeAssets="analyzers"` is ignored by the .NET 9 SDK, so declining would mean a severity
  override in the consumer's own repository rather than one word in their project file.
- **Shipping them inside `Eluvion` and setting `error` from a `.globalconfig` in the package.**
  Rejected, and it is the aggressive version of the same mistake: a build that was green goes
  red on the install, and the cheapest way back to green is `NoWarn`, not design work. Teaching
  the suppression reflex costs more than the rule is worth, and nothing takes it away again.
- **Keeping the analyzer inside this repository and publishing nothing.** Rejected, and this
  was the first draft of this decision and the reasoning in the ticket it came from. It
  protects consumers from a rule they did not ask for, which an opt-in package does as well,
  and it gives up the reader the rules exist for.
- **Severity in the code rather than in `.editorconfig`.** Rejected. A
  `DiagnosticSeverity.Error` in the descriptor cannot be lowered per directory or per file,
  and it decides for every installer what only a repository can decide.

## Consequences

- `Eluvion.Rules` is a public package id, published by the same tag-driven workflow as
  `Eluvion`. That is a one-way door: an id cannot be unpublished, and a version cannot be
  taken back once it is out.
- The package is a `DevelopmentDependency`, so installing it does not pass the rules on to
  the consumers of whoever installed it. Each repository opts in for itself.
- This repository references the project `src/Eluvion.Rules`. The project reference replaces the
  package here. It keeps the three ids at `error` in its own `.editorconfig` and has no violation.
- The rules run over every project but `src/Eluvion.Rules`. A project cannot analyze itself, so
  they hold there by hand.
- Because an analyzer fails silently — a `Microsoft.CodeAnalysis.CSharp` above the compiler in
  the SDK runs no analysis at all and only warns `CS9057` — a pin is not enough on its own.
  `tests/Eluvion.Canary` breaks every enforced rule on purpose, stays out of `Eluvion.sln`, and
  CI builds it and expects the failure. A rule enforced by nothing would otherwise look exactly
  like a rule nobody breaks. The alternative — writing a violation into `src/Eluvion` from the
  workflow and deleting it again — was rejected: it edits the project that gets packed, and an
  interrupted run leaves it edited.

## Addendum, December 2026

The decision stands, and the general rules have moved out of the package.

- `ELV15` to `ELV18` and `ELV20` to `ELV24` left `Eluvion.Rules`. Strictify holds them as
  `STRICT1021` to `STRICT1024` and `STRICT2001` to `STRICT2005`.
- `src/Eluvion` and `tests/Eluvion.Tests` reference `Strictify.Harsh`. A breach fails their build,
  save for the few rules that only warn. The other projects of the solution reference
  `Strictify.Tolerant`, which warns.
- The Strictify package serves this repository alone. `PrivateAssets="all"` keeps it out of the
  packages we publish.
- The design guide lists every exception with its reason, under "The rules of Strictify".
- `ELV14`, smarts only wrap, has one exception: `.Yield(…)` with one answer for each case of a
  `OneOf` outcome. It is `.Answered(…).Yield()` said at once. The design guide says why, under
  "Smarts".
