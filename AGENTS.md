# Eluvion

Use cases as objects, for .NET. [README.md](README.md) shows the four primitives, and [docs/usecase-design.md](docs/usecase-design.md) designs one use case step by step.

## Rules

[Strictify](https://github.com/Meerownymous/Strictify) fails the build of every project on the general C# rules, and its pages give the reason for each. [docs/design-rules.md](docs/design-rules.md) holds Eluvion's own rules, and [Texts](#texts) below holds the form of each text.

### Exceptions of this repo

The code follows the rules it teaches. It leaves them where the table says, with an option in `.editorconfig` or a pragma beside the line:

| Where | What passes | Why |
| --- | --- | --- |
| `STRICT4001`, in `.editorconfig` | a class of `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow` or `IFact` without that noun | [a step is named for its result](docs/design-rules.md#a-step-is-named-for-its-result) |
| `STRICT4006`, in `.editorconfig` | `Craft`, `Effect` and `Trigger` echo what they take | they are the words of the chain |
| `STRICT4008`, in `.editorconfig` | longer remarks on the seven interfaces of a chain | the remarks teach how to design a step, as [Doc comments](#doc-comments) says |
| `CS1591`, in the projects of `src/Eluvion`, `src/Eluvion.Pictures` and `tests/Eluvion.Tests` | a member without a doc comment | a member that implements an interface has its comment there |
| `Watching` | `STRICT1001`, `STRICT1010` and `STRICT1012` | [ADR 0003](docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md) |
| `Watching` | five `is { }` that ask the `AsyncLocal` for the watch | [ADR 0003](docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md): an unwatched run has no watch |
| `Boxed` in `Watching` | one `is { }` on a yielded value | the compiler holds a value of an open `T` possibly null |
| `Stretch` in `Watching` | `STRICT1003` around the class | a `using` ends a watched stretch, so it is an `IDisposable` alone |
| `CraftLink`, `Effected`, `Triggered`, `Unchanged` and `TriggerLink` | `STRICT1020` in their files | [ADR 0003](docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md): a link joins two steps, and an envelope would note it as a step of its own |
| `Pictured` and its private `Unwatched` | `STRICT1003` around each class | [ADR 0003](docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md): a test sees its run through the watch of `Watching`, and a `using` ends that stretch |
| `AnsweredOutcome` | `ELV14` around `.Yield(…)` with an answer for each case | [ADR 0002](docs/adr/0002-the-rules-ship-as-their-own-package.md) |
| `ArrivedScalar` | `STRICT1016` around one comparison | it is the one class of `src/Eluvion` that takes a value from a third party: [null stops at the boundary](docs/design-rules.md#null-stops-at-the-boundary) |
| `Bound` in each rule of `src/Eluvion.Rules` | `STRICT1016` around one comparison | Roslyn answers null where a lambda has no type or `nameof` no method; the rule then stays silent, for an analyzer must not throw |
| `PicturesFolderScalar`, `NodeAnswer` and `PageJson` of the pictures | `STRICT1016` around one comparison each | `Environment`, the visit of Roslyn and System.Text.Json answer null where nothing is there: [STRICT1016](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1016.md#null-at-the-border-of-a-third-party-api) |
| `StandInBranch` of the examples | `STRICT1016` around one comparison | the `IBranch` of Apia hands over an entity of an open `T`: [STRICT1016](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1016.md#null-at-the-border-of-a-third-party-api) |
| `ClassLabel` of the pictures | `STRICT1022` around one call of `GetType()` | a step hands itself on as `this`, so the object alone knows its class; the label writes the name and decides nothing by it; a name through an interface would give each step a second one |
| `src/Eluvion.Rules` | the rules of Eluvion hold by hand | a project cannot analyze itself |

The pictures tool keeps an absence in its own data as a value, such as an empty `Doc` or an empty text. What it needs from outside comes through `ArrivedScalar`, and its absence stops the tool.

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
/// <c>ReservedStock</c>. A write that makes a new value, such as
/// an id, is an <see cref="ICraft{TIn,TOut}"/>. A check that
/// fails throws.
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

Every step of an app built on Eluvion carries a one-sentence `<summary>`, and the pictures speak in those sentences. Each use case has a test that runs it under `using var picture = new Pictured("<what happens>");`, and one for every other outcome.

After a change to a use case or a step, we draw the pictures and look at the pages the tool names:

```bash
dotnet run --project src/Eluvion.Pictures.Tool -- \
    --app <app folder> --tests <test project> --out pictures
```

## Texts

`scripts/prose-check` holds a text to its form, in the workflow `prose` or by hand, and a review holds the rest. Each of its modes but `title` holds a sentence to twenty-five words.

| Text | Blocks | Limit | Held by |
| --- | --- | --- | --- |
| Commit message | an order that begins with its verb | 20 words | a review |
| Issue title, pull request title | an order that begins with its verb | 15 words | `prose-check title`, which turns down an article or a plural as the first word; a review, the verb |
| Issue | Situation, `## Why`, `## Wish` with its goal first, `## Done when` | 150 words | `prose-check issue`; a review, the situation and the goal |
| Pull request | `## What`, `## Why`, `## Verified` | 120 words | `prose-check pr` |
| ADR | `## Decision`, `## Why`, `## Consequences`, `## Rejected` | 250 words | `prose-check adr`; a review, `## Rejected` |
| README, AGENTS.md, a file in `docs` | text and code | 4 sentences in a row, 72 characters in a line of code | `prose-check readme` |
| Doc comment | one sentence | 25 words | [STRICT4008](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4008.md), in the build |

Two texts stay out of the check:

| Text | Why |
| --- | --- |
| `GLOSSARY.md` | it keeps the format of the domain-modeling skill, whose `**Term**:` lines read to the check as one run of 25 sentences |
| `docs/agents/*` | they are copies of templates that the agent skills share across repos |

The template `templates/eluvion-agents/AGENTS.md` keeps its own copy of the `.editorconfig` lines of Eluvion.Rules, for a project reads it without this repository.
