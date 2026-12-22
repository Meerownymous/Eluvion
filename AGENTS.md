# Eluvion

Use cases as objects, for .NET. [README.md](README.md) shows the four primitives, and [docs/usecase-design.md](docs/usecase-design.md) designs one use case step by step.

## Rules

[Strictify](https://github.com/Meerownymous/Strictify) fails the build of every project on the general C# rules, and its pages give the reason for each. [docs/design-rules.md](docs/design-rules.md) holds Eluvion's own rules, and [Texts](#texts) below holds the form of each text.

### Exceptions of this repo

The code follows the rules it teaches. It leaves them where the table says, with an option in `.editorconfig` or a pragma beside the line:

| Where | What passes | Why |
| --- | --- | --- |
| `STRICT4001`, in `.editorconfig` | a class of `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow`, `IFact`, `IUseCase`, `IExtending` or of `IText`, `IScalar`, `IMap` of Tonga without that noun | [a step is named for its result](docs/design-rules.md#a-step-is-named-for-its-result), a form of `IExtending` for the steps it gives back, and Tonga names its own texts `Trimmed` and `Joined` |
| `STRICT4006`, in `.editorconfig` | `Craft`, `Effect` and `Trigger` echo what they take | they are the words of the chain |
| `STRICT4008`, in `.editorconfig` | longer remarks on the seven interfaces of a chain | the remarks teach how to design a step, as [Doc comments](#doc-comments) says |
| `CS1591`, in the projects of `src/Eluvion`, `src/Eluvion.Pictures` and `tests/Eluvion.Tests` | a member without a doc comment | a member that implements an interface has its comment there |
| `RecordedCraft`, `RecordedEffect`, `RecordedTrigger` and `RecordedFlow` of `src/Eluvion/Watch`, and `PicturedUseCase` of the pictures, in `.editorconfig` | `STRICT1022` on `GetType()` of the step or the use case they wrap, read once as they are built | [ADR 0006](docs/adr/0006-an-extending-decorates-the-seed-of-a-chain.md): the passage keeps the class of the step, which the object alone knows; it names the step and decides nothing by it |
| `Boxed` | one `is { }` on a recorded value | the compiler holds a value of an open `T` possibly null |
| `AnsweredOutcome` | `ELV14` around `.Yield(…)` with an answer for each case | [ADR 0002](docs/adr/0002-the-rules-ship-as-their-own-package.md) |
| `UseCaseSmarts`, in `.editorconfig` | `ELV14` on `Yield(wish)` | the edge where a caller runs a use case, as `AnsweredOutcome` is where it answers an outcome |
| `Arrived` | `STRICT1016` around one comparison | it is the one class of `src/Eluvion` that takes a value from a third party: [null stops at the boundary](docs/design-rules.md#null-stops-at-the-boundary) |
| `IsCalledOff` and `FailureAsCase` | `STRICT1022` around one type test each | `HttpClient` throws its timeout as a cancellation, and only the `TimeoutException` inside tells the two apart |
| `Bound` in each rule of `src/Eluvion.Rules` | `STRICT1016` around one comparison | Roslyn answers null where a lambda has no type or `nameof` no method; the rule then stays silent, for an analyzer must not throw |
| `PicturesFolder`, `NodeAnswer` and `AsDrawing` of the pictures | `STRICT1016` around one comparison each | `Environment`, the visit of Roslyn and System.Text.Json answer null where nothing is there: [STRICT1016](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1016.md#null-at-the-border-of-a-third-party-api) |
| `StandInBranch` of the examples | `STRICT1016` around one comparison | the `IBranch` of Apia hands over an entity of an open `T`: [STRICT1016](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1016.md#null-at-the-border-of-a-third-party-api) |
| `ClassLabel` of the pictures | `STRICT1022` around one call of `GetType()` | a passage hands its value on as `object`, so the object alone knows its class, which the label writes without deciding anything by it |
| `ShapesDrawingTests` of the pictures | `STRICT1019` and `STRICT5001` around its constructor | xunit hands a fixture to a constructor alone and knows it by its class; it compiles Eluvion once for all cases: [STRICT5001](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT5001.md#what-a-fixture-does) |
| `src/Eluvion.Rules` | the rules of Eluvion hold by hand | a project cannot analyze itself |

The pictures tool keeps an absence in its own data as a value, such as an empty `Doc` or an empty text. What it needs from outside comes through `Arrived`, and its absence stops the tool.

A new rule adds a method that breaks it to `tests/Eluvion.Canary`, and its id to the list of the CI step `Prove The Analyzer Runs`. The canary stays out of `Eluvion.sln`, and [ADR 0002](docs/adr/0002-the-rules-ship-as-their-own-package.md) says why it exists.

### Doc comments

A project that uses Eluvion sees its interfaces and nothing else, so the seven interfaces of a chain carry the rules. `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow`, `IFact` and `ISection` each have two parts:

| Part | What it holds |
| --- | --- |
| `<summary>` | what the thing is, in one sentence in the present tense |
| `<remarks>` | how to name an implementation, one or two examples, the mistake the interface invites, and a link to its section of the design rules |

```csharp
/// <summary>
/// A step that acts on the world outside and lets the value
/// travel on unchanged.
/// </summary>
/// <remarks>
/// Name it for the state it reaches: <c>InRepo</c>,
/// <c>ReservedStock</c>. A step writes or turns, never both. A
/// check that fails throws.
/// The design rules set it beside the other kinds of step:
/// <see href="…/docs/design-rules.md#a-step-is-one-of-five-kinds">
/// A step is one of five kinds</see>.
/// </remarks>
```

## Agent skills

### Issue tracker

Issues live as GitHub issues in `Meerownymous/Eluvion`, via the `gh` CLI. See `docs/agents/issue-tracker.md`.

### Triage labels

The five canonical roles, each label string equal to its name. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: `GLOSSARY.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.

## Pictures of the use cases

Every step of an app built on Eluvion carries a one-sentence `<summary>`. The pictures speak in those sentences. Each use case has a test that runs it as `useCase.Pictured("<what happens>").Yield(wish)`, and one for every other outcome.

After a change to a use case or a step, we draw the pictures and look at the pages the tool names:

```bash
dotnet run --project src/Eluvion.Pictures.Tool -- \
    --app <app folder> --tests <test project> --out pictures
```

## Publish

The maintainer tags a commit of `main` with the version, such as `0.3.0`, and pushes the tag. That starts the job `publish` of `ci-cd.yml`, which pushes the packages in `PROJECTS_TO_PACK` to NuGet.

The job stores no key, for nuget.org trusts it through a policy under Trusted Publishing:

| Setting | Value |
| --- | --- |
| Repository owner | `Meerownymous` |
| Repository | `Eluvion` |
| Workflow file | `ci-cd.yml` |
| Secret `NUGET_USER` of the repository | the profile name of the nuget.org account that owns the policy |

## Texts

`scripts/prose-check` holds a text to its form, in the workflow `prose` or by hand, and a review holds the rest. Each of its modes but `title` and `commit` holds a sentence to twenty-five words.

| Text | Blocks | Limit | Held by |
| --- | --- | --- | --- |
| Commit message | an order that begins with its verb | 20 words | `prose-check commit` on the title of each commit that a pull request brings, which turns down an article or a plural as the first word; a review, the verb |
| Issue title, pull request title | an order that begins with its verb | 15 words | `prose-check title`, which turns down an article or a plural as the first word; a review, the verb |
| Issue | `**Goal:**` in a line of its own, `## Why`, `## Today`, `## Done when` | 150 words | `prose-check issue`, which wants the goal in the first line; a review, whether the why speaks of the goal |
| Pull request | `## What`, `## Why`, `## Verified` | 120 words | `prose-check pr` |
| ADR | `## Decision`, `## Why`, `## Consequences`, `## Rejected` | 250 words | `prose-check adr`; a review, `## Rejected` |
| README, AGENTS.md, a file in `docs` | text and code | 4 sentences in a row, 72 characters in a line of code | `prose-check readme`; `GuideCodeBlocksTests`, which finds each C# block of a guide in the code, its whitespace aside, so a block may break a line that the code keeps whole |
| Doc comment | one sentence | 25 words | [STRICT4008](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4008.md), in the build |

Two texts stay out of the check:

| Text | Why |
| --- | --- |
| `GLOSSARY.md` | it keeps the format of the domain-modeling skill, whose `**Term**:` lines read to the check as one run of 25 sentences |
| `docs/agents/*` | they are copies of templates that the agent skills share across repos |

The template `templates/eluvion-agents/AGENTS.md` keeps its own copy of the `.editorconfig` lines of Eluvion.Rules, for a project reads it without this repository.
