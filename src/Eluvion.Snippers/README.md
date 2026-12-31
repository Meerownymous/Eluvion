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
| [ELV1](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV1.md) | No bool in a chain's value |
| [ELV4](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV4.md) | No control flow decides a chain's shape |
| [ELV14](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV14.md) | A smart only wraps |
| [ELV25](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV25.md) | A use case declares its own input and outcome |
| [ELV26](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV26.md) | The parts of an input or an outcome are nested in it |
| [ELV27](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV27.md) | A use case shows only its input and its outcome |
| [ELV28](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV28.md) | A stored record stays behind its boundary, once you say what is stored |
| [ELV29](https://github.com/Meerownymous/Eluvion/blob/main/docs/rules/ELV29.md) | An option does something |

Each page says what the rule reports and what passes. The
[design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md) give the reasons.

These rules are only about Eluvion. The general C# rules, for example about casts or layout, are in
[Snippers](https://github.com/Meerownymous/Snippers), which has two packages as well.

## Say what is stored

ELV28 only works if your `.editorconfig` says what your storage keeps. Its page explains each key:

```ini
[*.cs]
eluvion.stored_namespaces = Shop.Entities
```

## Change the severity of a rule

Your `.editorconfig` can set each rule to another severity, for the whole project or for a folder:

```ini
[*.cs]
dotnet_diagnostic.ELV4.severity = none
```

## If you used Eluvion.Rules

These two packages replace Eluvion.Rules. The ids `ELV1`, `ELV4` and `ELV14` stay the same, so a pragma still works.

| Step | What you do |
| --- | --- |
| 1 | Remove the old package: `dotnet remove package Eluvion.Rules` |
| 2 | Add `Eluvion.Snippers.Harsh` if you had raised the rules to `error`, and `Eluvion.Snippers.Tolerant` otherwise |
| 3 | Delete the lines `dotnet_diagnostic.ELV….severity = error` from your `.editorconfig` |
| 4 | Set `ELV25`, `ELV26` and `ELV27` to `none` until your use cases follow them, because they are new |

## What stops the build

| Id | When |
| --- | --- |
| `ELV901` | the project references more than one package with these rules |
| `ELV902` | `RunAnalyzers` or `RunAnalyzersDuringBuild` is `false`, and the project uses Harsh |

## Why they are separate packages

If you install Eluvion, you only get the library, and a green build stays green.
[ADR 0002](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0002-the-rules-ship-as-their-own-package.md)
says why.
