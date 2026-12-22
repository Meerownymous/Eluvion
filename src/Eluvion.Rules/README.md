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

Each diagnostic states the correction rather than the rule's name, and carries a link to the
reasoning in the [design guide](https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#design-rules).

The three rules are about Eluvion alone. The general C# rules, such as a cast or the layout, are held by
[Strictify](https://github.com/Meerownymous/Strictify), which comes as a package of its own.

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

The same file lowers a rule, per directory where you want it narrower:

    dotnet_diagnostic.ELV4.severity = none

## Why it is a package of its own

Eluvion itself does not carry the rules. Installing the library gets you the library, and a
build that was green stays green. Opting into the rules is a separate sentence — see
[ADR 0002](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0002-the-rules-ship-as-their-own-package.md).
