# The analyzer stays in the repository

The design rules that a compiler can decide live in `src/Eluvion.Analyzers` and fail the
build of this repository. That project is **not** part of the published package: the
reference to it carries `PrivateAssets="all"` and `ReferenceOutputAssembly="false"`, and the
project itself is not packable, so a consumer of Eluvion gets the library and nothing else.

The rules are a statement about how Eluvion is written, not a condition a consumer has to
meet. A consumer writes their own use cases, in their own house style, and a package has no
business failing their build over `??`.

## Considered Options

- **Shipping the analyzer in the package.** Rejected. A packaged analyzer arrives switched
  on, and `ExcludeAssets="analyzers"` on the `PackageReference` is ignored by the .NET 9 SDK,
  so the one documented way to decline it does not work. Every consumer would inherit rules
  about an interior they are not writing, with suppression as the only way out — and the
  suppression reflex, once learned, cannot be taken away again.
- **Shipping it as a second, opt-in package.** Rejected for now. Nobody has asked for the
  rules outside this repository, and a package is a promise about a version, a target and a
  release note. Where someone does ask, this is the option to revisit: the analyzer project
  is already separate, so the change is a packaging one and not a redesign.
- **Severity in the code rather than in `.editorconfig`.** Rejected. A `DiagnosticSeverity.Error`
  in the descriptor cannot be lowered per directory or per file, and it moves a repository
  policy into a compiler extension. The analyzer reports a warning; `.editorconfig` raises
  each `ELV` id to `error`, which is what turns a diagnostic into a build failure.

## Consequences

- The analyzer runs over `src/Eluvion` and `tests/Eluvion.Tests`, which is where the rules
  are about. It does not run over its own project: a project cannot analyze itself, so the
  rules hold there by hand.
- `Microsoft.CodeAnalysis.CSharp` is pinned below the compiler in the SDK that runs it. A
  newer one silently runs no analysis at all and only warns `CS9057`, which would leave the
  build green and the rules unenforced — the one failure mode worth a pin.
- Because that failure mode is silent, a pin is not enough on its own: `tests/Eluvion.Canary`
  breaks every enforced rule on purpose, stays out of `Eluvion.sln`, and CI builds it and
  expects the failure. A rule enforced by nothing would otherwise look exactly like a rule
  nobody breaks. The alternative — writing a violation into `src/Eluvion` from the workflow
  and deleting it again — was rejected: it edits the project that gets packed, and an
  interrupted run leaves it edited.
