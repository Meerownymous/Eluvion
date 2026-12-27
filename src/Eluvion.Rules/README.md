# Eluvion.Rules

The design rules of [Eluvion](https://github.com/Meerownymous/Eluvion) as compiler diagnostics. A broken rule shows
in the build, at the line that breaks it.

Install it where you write use cases:

```bash
dotnet add package Eluvion.Rules
```

## The rules

| Id | Rule | What it flags |
| --- | --- | --- |
| `ELV1` | No bool in a chain's value | `ISeed<bool>`, `ICraft<T, bool>`, a step whose envelope names `bool` as the value it yields, and a step built in place on one; a `bool` inside a method, a `Func<bool>` handed to a branching step and an `IFact<bool>` are untouched |
| `ELV4` | No control flow deciding a chain's shape | An `if`, a `switch` or a `?:` holding a call that yields a chain, as `seed.Craft(...)` and `flow.Matching(...)` do; a branch that only picks a step passes, on purpose |
| `ELV14` | Smarts only wrap | In an extension method on one of the library's interfaces, or one that answers with one, a call that runs what it is called on — `Yield`, `Act`, `Fire`, `Holds`, and `Value` on a Tonga scalar — and every `await`; a lambda, an anonymous method and a local function inside the smart are untouched, and so is every method that is no smart |

Each diagnostic states the correction and links its reasons in the
[design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#the-build-holds-three-rules).

The three rules are about Eluvion alone. The general C# rules, such as a cast or the layout, are held by
[Strictify](https://github.com/Meerownymous/Strictify), which comes as a package of its own.

## The two composition rules reach only a chain

`ELV1` and `ELV4` are about how a chain is assembled. They ask the compiler for the library's own interfaces and leave
the spelling of a name alone. They find `bool` as a type argument of one of them, and a branch holding a call that
yields one. Neither rule reaches into a step's own methods, as the
[design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md) say.

### ELV4 leaves gaps on purpose

A branch that picks a step and hands it on passes:

```csharp
ICraft<Post, Post> step = draft ? new Drafted() : new Published();
return seed.Craft(step);
```

So does `seed.Craft(draft ? new Drafted() : new Published())`, and so does a step or a chain built with `new` inside
the branch. A branching step of the library is written that way, as `BranchAsCraft` shows:

```csharp
(condition() ? onTrue : onFalse).Yield(value)
```

We do not want the rule to flag the pattern it asks for. A rule that flags correct code teaches the suppression
reflex, and nothing takes that away again. Following a picked step through a variable would need dataflow across
statements as well. `ELV4` flags the shape with no defence, the chain itself assembled inside the branch:

```csharp
return draft
    ? seed.Craft(new Drafted())
    : seed.Craft(new Published());
```

## Severity is yours

Every rule arrives as a warning. Raising it to an error makes it a wall, and that decision belongs to your
repository:

```ini
# .editorconfig
[*.cs]
dotnet_diagnostic.ELV1.severity = error
dotnet_diagnostic.ELV4.severity = error
dotnet_diagnostic.ELV14.severity = error
```

The same file lowers a rule in a directory where you want it narrower:

```ini
dotnet_diagnostic.ELV4.severity = none
```

## Why it is a package of its own

Eluvion itself carries no rules. Installing the library gets you the library, and a build that was green stays green.
Opting into the rules is a sentence of its own, as
[ADR 0002](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0002-the-rules-ship-as-their-own-package.md)
says.
