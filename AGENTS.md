# Eluvion

Use cases as objects, for .NET. [README.md](README.md) shows the four primitives, and [docs/usecase-design.md](docs/usecase-design.md) shows how to design a use case step by step.

## Rules

[Snippers](https://github.com/Meerownymous/Snippers) checks the general C# rules in every project and fails the build if one is broken. Its pages give the reason for each rule. [docs/design-rules.md](docs/design-rules.md) has Eluvion's own rules, and [Texts](#texts) below says which form each text has.

### Exceptions of this repo

The code follows the rules it teaches. The table lists the only exceptions, set by an option in `.editorconfig` or a pragma next to the line:

| Where | What passes | Why |
| --- | --- | --- |
| `SNIP4001_InterfaceNoun`, in `.editorconfig` | a class that implements `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow`, `IFact`, `IUseCase`, `IExtending`, `IRefusal` or Tonga's `IText`, `IScalar`, `IMap`, and doesn't have that noun in its name | [a step is named for its result](docs/design-rules.md#a-step-is-named-for-its-result), a form of `IExtending` is named for the steps it returns, a refusal is named for its kind, and Tonga itself calls its texts `Trimmed` and `Joined` |
| `SNIP4006_EchoingMethod`, in `.editorconfig` | the methods `Craft`, `Effect` and `Trigger`, which have the name of what they take | they are the words of the chain |
| `SNIP4008_OneSentenceComment`, in `.editorconfig` | longer remarks on the seven interfaces of a chain | the remarks teach how to design a step, see [Doc comments](#doc-comments) |
| `CS1591`, in the projects of `src/Eluvion`, `src/Eluvion.Pictures` and `tests/Eluvion.Tests` | a member without a doc comment | if a member implements an interface, its comment is on the interface |
| `Boxed` | one `is { }` on a recorded value | the compiler thinks that a value of an open `T` may be null |
| `AnsweredOutcome` | `ELV14_SmartRun` around `.Yield(…)` with an answer for each case | [ADR 0002](docs/adr/0002-the-rules-ship-as-their-own-package.md) |
| `examples`, in `.editorconfig` | `ELV25_ForeignRecord`, `ELV26_ScatteredPart` and `ELV27_SurplusNesting` | their use cases still hand out stored entities, until a later change |
| `UseCaseSmarts`, in `.editorconfig` | `ELV14_SmartRun` on `Yield(wish)` | this is the edge where a caller runs a use case, just as `AnsweredOutcome` is the edge where it answers an outcome |
| `NullFallback` | `SNIP1016_NullLiteral` around one comparison | a third-party API returns null, and only this class accepts it: [null stops at the boundary](docs/design-rules.md#null-stops-at-the-boundary) |
| `NullFallback` and `NoNull` | `SNIP1026_NullableSignature` on the value they take | a third-party API returns null, and only these two accept it: [null stops at the boundary](docs/design-rules.md#null-stops-at-the-boundary) |
| `ClassLabel`, `TextLabel`, `VerbatimTextLabel`, `ThrownLabel`, `UnionLabel` and `CountLabel` of the pictures | `SNIP1022_ClassQuestion` around one check of the class of a value | a label is designed to write values of any class, and a passage passes its value on as `object` |
| `NoSuch<T>`, `Unacceptable<T>`, `Forbidden<T>`, `Conflict<T>` and `GivenContent<T>` | `where T : notnull` | without it the compiler reports `CS8603`, because `Content()` could return null |
| `EntityScopes` and `JoinedIdentity` of `examples/Apia.StandIn` | `SNIP1022_ClassQuestion` around one check of the class of the entity | the method is designed to take any entity, and the class handles only one |
| `src/Eluvion.Snippers` | the build doesn't check the rules of Eluvion here, so we check them by hand | a project can't analyze itself |

If the pictures tool has nothing to store in its own data, it stores an empty `Doc`, an empty text or a similar value. What it needs from outside comes through `NoNull`, which stops the tool if the value is missing, or through `NullFallback`.

[Eluvion.Snippers](src/Eluvion.Snippers/README.md) has Eluvion's own rules, and one pack makes the packages `Harsh` and `Tolerant` of it. For a new rule, add these files. `scripts/package-check` finds it by them and proves that it runs:

| File | What it contains |
| --- | --- |
| `src/Eluvion.Snippers/<Folder>/<Name>Rule.cs` | the rule, with a `PagedDescriptor` |
| `tests/Eluvion.Tests/Rules/<Name>RuleTests.cs` | what it reports and what passes |
| `docs/rules/<ID>.md` | its page |
| `tests/Eluvion.Canary/<ID>.cs` | code that breaks it, with its options in `<ID>.editorconfig`. The folder has no project, and [ADR 0002](docs/adr/0002-the-rules-ship-as-their-own-package.md) says why it exists |

The files in `src/Eluvion.Snippers/Boilerplate` are copies from [Snippers](https://github.com/Meerownymous/Snippers/tree/main/src/Snippers). Change them there first. Only `ProjectNames.cs` and `IsTestProject.cs` no longer exist there, so change them here. The package `Snippers.Boilerplate` is planned to replace them.

### Doc comments

A project that uses Eluvion only sees its interfaces, so the rules are in the comments of the seven interfaces of a chain. `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow`, `IFact` and `ISection` each have two parts:

| Part | What it says |
| --- | --- |
| `<summary>` | what the thing is, in one sentence in the present tense |
| `<remarks>` | how to name an implementation, one or two examples, the mistake that is easy to make with the interface, and a link to its section of the design rules |

```csharp
/// <summary>
/// Step that acts on the outside world and passes the value on
/// unchanged.
/// </summary>
/// <remarks>
/// Name it after the state it reaches: <c>InRepo</c>,
/// <c>ReservedStock</c>. A step either writes or transforms, never
/// both. A check that fails throws.
/// The design rules compare it with the other kinds of step:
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

Every step of an app built on Eluvion has a one-sentence `<summary>`. The pictures show those sentences. Each use case has a test that runs it as `useCase.Pictured("<what happens>").Yield(wish)`, and another such test for every other outcome.

After we change a use case or a step, we draw the pictures and look at the pages that the tool lists:

```bash
dotnet run --project src/Eluvion.Pictures.Tool -- \
    --app <app folder> --tests <test project> --out pictures
```

## Publish

The maintainer tags a commit of `main` with the version, such as `0.3.0`, and pushes the tag. This starts the job `publish` of `ci-cd.yml`, which pushes the packages in `PROJECTS_TO_PACK` to NuGet.

The job needs no stored key, because nuget.org trusts it through a policy under Trusted Publishing:

| Setting | Value |
| --- | --- |
| Repository owner | `Meerownymous` |
| Repository | `Eluvion` |
| Workflow file | `ci-cd.yml` |
| Secret `NUGET_USER` of the repository | the profile name of the nuget.org account that owns the policy |

## Texts

`scripts/prose-check` checks the form of a text, in the workflow `prose` or when you run it by hand. A review checks the rest. In every mode except `title` and `commit`, a sentence may have at most twenty-five words.

| Text | Blocks | Limit | Checked by |
| --- | --- | --- | --- |
| Commit message | an order that begins with its verb | 20 words | `prose-check commit` on the title of each commit in a pull request, which rejects an article or a plural as the first word; a review checks the verb |
| Issue title, pull request title | an order that begins with its verb | 15 words | `prose-check title`, which rejects an article or a plural as the first word; a review checks the verb |
| Issue | `## Goal`, `## Why`, `## Today`, `## Done when` | 150 words | `prose-check issue`; a review checks whether the why is about the goal |
| Pull request | `## Goal`, `## What`, `## Why`, `## Verified` | 150 words | `prose-check pr` |
| ADR | `## Decision`, `## Why`, `## Consequences`, `## Rejected` | 250 words | `prose-check adr`; a review checks `## Rejected` |
| README, AGENTS.md, a file in `docs` | text and code | 4 sentences in a row, 72 characters in a line of code | `prose-check readme`; `GuideCodeBlocksTests`, which looks for each C# block of a guide in the code and ignores whitespace, so a block may break a line that is whole in the code |
| Doc comment | one sentence | 25 words | [SNIP4008_OneSentenceComment](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP4008_OneSentenceComment.md), in the build |

The check skips two texts:

| Text | Why |
| --- | --- |
| `GLOSSARY.md` | it keeps the format of the domain-modeling skill, and the check would read its `**Term**:` lines as 25 sentences in a row |
| `docs/agents/*` | they are copies of templates that the agent skills share across repos |
