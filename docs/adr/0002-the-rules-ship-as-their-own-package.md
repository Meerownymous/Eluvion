# The rules ship as their own package

The design rules that a compiler can decide live in `src/Eluvion.Rules` and are published as
**`Eluvion.Rules`**, a package of its own. A project that writes use cases installs it and gets
the rules; a project that installs `Eluvion` gets the library and nothing else.

The point of the rules is the hurdle, and the hurdle is wanted where use cases are written —
which is mostly not this repository. A rule that only holds here would miss its reader. The
reader is an agent, and an agent routes around prose; a diagnostic it cannot route around is
the whole mechanism.

Severity is not in the analyzer. Every rule arrives as a warning, and raising an id to `error`
is a line of `.editorconfig` in the repository that wants the wall — here, and in any project
that installs the package.

## Considered Options

- **Shipping the rules inside the `Eluvion` package.** Rejected. `ELV17` and `ELV18` are
  syntax, with no semantic model and no reference to Eluvion, so they report on every file
  they see — including the code a codebase had before it ever heard of this library.
  `dotnet add package Eluvion` would then start talking about an existing `??` bestand that
  has nothing to do with a chain. The per-reference way out does not work either:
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
- This repository references the project rather than the package, keeps both ids at `error`
  in its own `.editorconfig`, and is at zero violations.
- The rules run over `src/Eluvion` and `tests/Eluvion.Tests`. They do not run over
  `src/Eluvion.Rules`: a project cannot analyze itself, so they hold there by hand.
- Because an analyzer fails silently — a `Microsoft.CodeAnalysis.CSharp` above the compiler in
  the SDK runs no analysis at all and only warns `CS9057` — a pin is not enough on its own.
  `tests/Eluvion.Canary` breaks every enforced rule on purpose, stays out of `Eluvion.sln`, and
  CI builds it and expects the failure. A rule enforced by nothing would otherwise look exactly
  like a rule nobody breaks. The alternative — writing a violation into `src/Eluvion` from the
  workflow and deleting it again — was rejected: it edits the project that gets packed, and an
  interrupted run leaves it edited.

## Addendum, December 2026

The decision stands; where the rules run has grown.

- The rules run over every project of this repository but `src/Eluvion.Rules`: `src/Eluvion`,
  `src/Eluvion.Pictures`, `src/Eluvion.Pictures.Tool`, every example, and the tests of each.
  Each project references `src/Eluvion.Rules` as an analyzer, as the library does.
- The package carries the layout rules of Apia as `ELV20` to `ELV24`. They read the syntax alone,
  like `ELV15` to `ELV18`, so they speak in every file of a project that installs the package.
  This repository keeps `ELV20` at `error` and `ELV21` to `ELV24` at `warning`, as Apia does.
- One line is excepted: `ClassName` in `src/Eluvion.Pictures` asks an object for its type, with
  `ELV16` switched off around that call alone. The design guide says why, under
  "Null At The Boundary".
- `ELV14`, smarts only wrap, is an analyzer now, at `error`. One smart is excepted: `.Yield(…)`
  with one answer for each case of a `OneOf` outcome, which is `.Answered(…).Yield()` said at
  once, with `ELV14` switched off around it alone. The design guide says why, under "Smarts".
