# Eluvion.Rules

The design rules of [Eluvion](https://github.com/Meerownymous/Eluvion) as compiler
diagnostics, so breaking one is something you read in the build rather than in a document.

Install it where you write use cases:

    dotnet add package Eluvion.Rules

## The rules

| Id | Rule | What it flags |
| --- | --- | --- |
| `ELV1` | No bool in a chain's value | `ISeed<bool>`, `ICraft<T, bool>`, a step whose envelope names `bool` as the value it yields, and a step built in place on one; a `bool` inside a method, a `Func<bool>` handed to a branching step and an `IFact<bool>` are untouched |
| `ELV4` | No control flow deciding a chain's shape | An `if`, a `switch` or a `?:` holding a call that yields a chain, as `seed.Craft(...)` and `flow.Matching(...)` do; a branch that only picks a step passes, on purpose |
| `ELV14` | Smarts only wrap | In an extension method on one of the library's interfaces, or one that answers with one, a call that runs what it is called on — `Yield`, `Act`, `Fire`, `Holds`, and `Value` on a Tonga scalar — and every `await`; a lambda, an anonymous method and a local function inside the smart are untouched, and so is every method that is no smart |
| `ELV15` | No casting | `(Text)given`, an unboxing and `given as Text`; `(int)someLong` converts a value and is untouched, and so is `(Func<int>)(() => 42)`, which gives a lambda the type an overload asks for |
| `ELV16` | No type inspection | `given is Text`, `given is Text text`, a case or a switch arm on a type, and `given.GetType()`; `is null`, `is false`, `is { Length: 0 }`, `nameof` and `typeof` are untouched |
| `ELV17` | No `??` | `??` and `??=` |
| `ELV18` | No null-forgiving `!` | `given!`; an inequality and a logical not are untouched |
| `ELV20` | A closing parenthesis stands level with its opening line | A `)` closing a pair that spans lines, unless it begins its line, behind at most other closing signs, at the indentation of the line holding its `(` |
| `ELV21` | A broken chain takes a line for each further call | In a chain broken at a `.`, a call behind the first that shares its line, and a `.` that begins a line at another depth than one level under the line the chain starts on |
| `ELV22` | A broken conditional begins a line with each of its signs | A `?` or `:` of a conditional spanning lines that does not begin a line one level under the conditional's first line, two levels where the condition holds a broken chain |
| `ELV23` | A broken expression body begins below its arrow | An expression body whose `=>` begins a line, whose `await` stands below its `=>`, or whose broken chain or conditional begins behind the `=>` |
| `ELV24` | A line holds one step | A call behind the first of its chain, each argument of a call that holds a call with arguments, and a body of more than one step, where any of them shares its line; an interpolated string and an attribute are read as one piece |

Each diagnostic states the correction rather than the rule's name, and carries a link to the
reasoning in the [design guide](https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#elegant-objects).

`ELV20` to `ELV24` are the layout rules of [Apia](https://github.com/Meerownymous/Apia), and
they are about how code stands on the page rather than what it does: a line holds one step, and a
construct that spans lines begins each of its parts on a line of its own, at a depth fixed by the
line it opened on. They read the syntax alone, so like `ELV15` to `ELV18` they speak in every file.

## The two composition rules reach only a chain

`ELV1` and `ELV4` are about how a chain is assembled, so they speak only where the library's own
interfaces do: `bool` as a type argument of one of them, and a branch holding a call that yields
one. Both put the question to the compiler and never to how a name is spelled. Inside a step's own
methods the language is the language — an `if`, a `bool` and a loop are ordinary there, and neither
rule reaches in.

`ELV4` reports too little rather than too much, and its gaps are deliberate. A branch that picks a
step and hands it on passes:

    ICraft<Post, Post> step = draft ? new Drafted() : new Published();
    return seed.Craft(step);

So does `seed.Craft(draft ? new Drafted() : new Published())`, and so does a step or a chain built
with `new` inside the branch. That is how a branching step is written — `CraftBranch`,
`EffectBranch` and `TriggerBranch` each end in `(condition() ? onTrue : onFalse)` — so a rule that
read a picked step as a chain would flag the pattern it asks for, and following the step a branch
puts in a variable would need dataflow across statements on top. A rule that cried wolf on correct
code would teach the suppression reflex, which nothing takes away again. What it does flag is the
shape with no defence: the chain itself assembled inside the branch.

## Severity is yours

Every rule arrives as a warning. Raising it to an error is what makes it a wall, and that is a
decision about your repository, not about the package:

    # .editorconfig
    [*.cs]
    dotnet_diagnostic.ELV1.severity = error
    dotnet_diagnostic.ELV4.severity = error
    dotnet_diagnostic.ELV14.severity = error
    dotnet_diagnostic.ELV15.severity = error
    dotnet_diagnostic.ELV16.severity = error
    dotnet_diagnostic.ELV17.severity = error
    dotnet_diagnostic.ELV18.severity = error
    dotnet_diagnostic.ELV20.severity = error
    dotnet_diagnostic.ELV21.severity = warning
    dotnet_diagnostic.ELV22.severity = warning
    dotnet_diagnostic.ELV23.severity = warning
    dotnet_diagnostic.ELV24.severity = warning

The same file lowers a rule, per directory where you want it narrower:

    dotnet_diagnostic.ELV17.severity = none

`ELV15` to `ELV18` are about the language, not about Eluvion: they hold for every file they see,
including code that never touches a chain. That is deliberate — they are about postponing a
decision to run time, which no chain is needed for — but it means a codebase that already
leans on a cast or on `??` will light up on the first build. Raise the severity once that is
dealt with, not before. The same holds for `ELV20` to `ELV24` in code laid out another way.

## Why it is a package of its own

Eluvion itself does not carry the rules. Installing the library gets you the library, and a
build that was green stays green. Opting into the rules is a separate sentence — see
[ADR 0002](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0002-the-rules-ship-as-their-own-package.md).
