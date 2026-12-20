# Eluvion

Use cases as objects, for .NET. Start with [README.md](README.md) for the four primitives,
[DESIGN_GUIDE.md](DESIGN_GUIDE.md) for the rules a step has to follow, and
[USECASE_DESIGN.md](USECASE_DESIGN.md) for the long form with worked examples.

## Rules

We follow the rules of the maintainer's private Home repo: `docs/naming.md`,
`docs/csharp-design.md`, `docs/csharp-stack.md`, `docs/writing.md` and `docs/workflow.md`. The files
of this repo name only what Eluvion adds to them or does differently. Where the two differ, this
repo's rule holds here.

[Strictify](https://github.com/Meerownymous/Strictify) fails the build of the library and its
tests on the general C# rules, and warns everywhere else. `src/Eluvion.Rules` holds Eluvion's own.
`.editorconfig` names the exceptions, and `DESIGN_GUIDE.md` gives the reason for each one.

## Agent skills

### Issue tracker

Issues live as GitHub issues in `Meerownymous/Eluvion`, via the `gh` CLI. See `docs/agents/issue-tracker.md`.

### Triage labels

The five canonical roles, each label string equal to its name. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: `GLOSSARY.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.

## Pictures of the use cases

In an app built on Eluvion, every use case is a class that hands its chain to `SeedEnvelope`, and
every step carries a one-sentence `<summary>`: the pictures speak in those sentences. Each use case
has at least one test that runs it under `using var picture = new Pictured("<what happens>");`, and
one for every way it can turn out otherwise. After a change to a use case or a step, run
`dotnet eluvion-pictures --app <app folder> --tests <test project> --out pictures` and look at the
pages it names.
