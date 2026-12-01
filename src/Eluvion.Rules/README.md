# Eluvion.Rules

The design rules of [Eluvion](https://github.com/Meerownymous/Eluvion) as compiler
diagnostics, so breaking one is something you read in the build rather than in a document.

Install it where you write use cases:

    dotnet add package Eluvion.Rules

## The rules

| Id | Rule | What it flags |
| --- | --- | --- |
| `ELV17` | No `??` | `??` and `??=` |
| `ELV18` | No null-forgiving `!` | `given!`; an inequality and a logical not are untouched |

Each diagnostic states the correction rather than the rule's name, and carries a link to the
reasoning in the [design guide](https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#elegant-objects).

## Severity is yours

Every rule arrives as a warning. Raising it to an error is what makes it a wall, and that is a
decision about your repository, not about the package:

    # .editorconfig
    [*.cs]
    dotnet_diagnostic.ELV17.severity = error
    dotnet_diagnostic.ELV18.severity = error

The same file lowers a rule, per directory where you want it narrower:

    dotnet_diagnostic.ELV17.severity = none

The rules are syntax, not Eluvion: they hold for every file they see, including code that
never touches a chain. That is deliberate — they are about postponing a decision to run time,
which no chain is needed for — but it means a codebase that already leans on `??` will light
up on the first build. Raise the severity once that is dealt with, not before.

## Why it is a package of its own

Eluvion itself does not carry the rules. Installing the library gets you the library, and a
build that was green stays green. Opting into the rules is a separate sentence — see
[ADR 0002](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0002-the-rules-ship-as-their-own-package.md).
