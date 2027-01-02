# Eluvion.Snippers

The design rules of [Eluvion](https://github.com/Meerownymous/Eluvion) as compiler diagnostics. If you break a rule,
the build shows you the line.

There are two packages with the same rules. Install one of them where you write use cases:

| Package | A broken rule |
| --- | --- |
| `Eluvion.Snippers.Harsh` | fails the build |
| `Eluvion.Snippers.Tolerant` | is a warning |

```bash
dotnet add package Eluvion.Snippers.Harsh
```

## The rules

| Id | Rule |
| --- | --- |
| [ELV1_ChainBool](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV1_ChainBool.md) | No bool in a chain's value |
| [ELV4_BranchedChain](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV4_BranchedChain.md) | No control flow decides a chain's shape |
| [ELV14_SmartRun](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV14_SmartRun.md) | A smart only wraps |
| [ELV25_ForeignRecord](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV25_ForeignRecord.md) | A use case declares its own input and outcome |
| [ELV26_ScatteredPart](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV26_ScatteredPart.md) | The parts of an input or an outcome are nested in it |
| [ELV27_SurplusNesting](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV27_SurplusNesting.md) | A use case shows only its input and its outcome |
| [ELV28_StoredRecord](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV28_StoredRecord.md) | A stored record stays behind its boundary, once you say what is stored |
| [ELV29_UnusableOption](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV29_UnusableOption.md) | An option does something |
| [ELV30_NestedChain](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV30_NestedChain.md) | No branching in a branching, no chain in a step |

Each page says what the rule reports and what passes. The
[design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md) give the reasons.

These rules are only about Eluvion. The general C# rules, for example about casts or layout, are in
[Snippers](https://github.com/Meerownymous/Snippers), which has two packages as well.

## Say what is stored

ELV28_StoredRecord only works if your `.editorconfig` says what your storage keeps. Its page explains each key:

```ini
[*.cs]
eluvion.stored_namespaces = Shop.Entities
```

If your app has its own use-case interface, list it as well. Without this line, no rule about use cases checks your app,
and the build doesn't tell you:

```ini
[*.cs]
eluvion.use_case_interfaces = IUseCase
```

## Change the severity of a rule

Your `.editorconfig` can set each rule to another severity, for the whole project or for a folder:

```ini
[*.cs]
dotnet_diagnostic.ELV4_BranchedChain.severity = none
```

## What stops the build

| Id | When |
| --- | --- |
| `ELV901_PackageChoice` | the project has more than one package with these rules, also through another project |
| `ELV902_SkippedRules` | the project uses Harsh, and `RunAnalyzers` or `RunAnalyzersDuringBuild` switches the rules off |

## Why they are separate packages

If you install Eluvion, you only get the library, and a green build stays green.
[The design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#the-build-holds-the-rules)
say why.
