# Eluvion.Rules

The design rules of [Eluvion](https://github.com/Meerownymous/Eluvion) as compiler diagnostics. If you break a rule,
the build shows you the line.

Install it where you write use cases:

```bash
dotnet add package Eluvion.Rules
```

## The rules

| Id | Rule | What it flags |
| --- | --- | --- |
| `ELV1` | No bool in a chain's value | `ISeed<bool>`, `ICraft<T, bool>`, a step whose envelope has `bool` as the type it yields, and a step built in place with such a type; it ignores a `bool` inside a method, a `Func<bool>` passed to a branching step and an `IFact<bool>` |
| `ELV4` | No control flow deciding a chain's shape | An `if`, a `switch` or a `?:` that contains a call that yields a chain, such as `seed.Craft(...)` or `flow.Matching(...)`; a branch that only picks a step is allowed on purpose |
| `ELV14` | Smarts only wrap | A smart is an extension method that extends or returns one of the library's interfaces. Inside a smart, the rule flags every `await` and every call that runs the object it is called on: `Yield`, `Act`, `Fire`, `Holds`, and `Value` on a Tonga scalar. It ignores a lambda, an anonymous method and a local function inside the smart, and every method that isn't a smart |

Each diagnostic tells you how to fix the code and links to the reasons in the
[design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#the-build-holds-three-rules).

The three rules are only about Eluvion. The general C# rules, for example about casts or layout, are in
[Snippers](https://github.com/Meerownymous/Snippers), which is a separate package.

## The two composition rules only check a chain

`ELV1` and `ELV4` are about how a chain is built. They ask the compiler for the library's own interfaces, so it doesn't
matter how something is named. `ELV1` finds `bool` as a type argument of these interfaces, and `ELV4` finds a
branch with a call that yields one of them. Neither rule looks into a step's own methods, as the
[design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md) say.

### ELV4 leaves gaps on purpose

A branch may pick a step and pass it on:

```csharp
ICraft<Post, Post> step = draft ? new Drafted() : new Published();
return seed.Craft(step);
```

`seed.Craft(draft ? new Drafted() : new Published())` is allowed too, and so is a step or a chain built with `new`
inside the branch. The library writes its own branching steps that way, for example `BranchAsCraft`:

```csharp
(condition() ? onTrue : onFalse).Yield(value)
```

Otherwise the rule would flag the very pattern it asks for. If a rule flags correct code, people get used to
suppressing it, and they never lose that habit. Following a picked step through a variable would also need dataflow
analysis across statements. `ELV4` flags the one shape that nothing justifies, a chain that is built inside the branch:

```csharp
return draft
    ? seed.Craft(new Drafted())
    : seed.Craft(new Published());
```

## Severity is yours

Every rule starts as a warning. If you raise it to an error, it fails the build. Your repository decides that:

```ini
# .editorconfig
[*.cs]
dotnet_diagnostic.ELV1.severity = error
dotnet_diagnostic.ELV4.severity = error
dotnet_diagnostic.ELV14.severity = error
```

In the same file, you can lower a rule or switch it off for a directory:

```ini
dotnet_diagnostic.ELV4.severity = none
```

## Why it is a separate package

Eluvion itself contains no rules. If you install the library, you only get the library, and a green build stays green.
You opt into the rules separately.
[ADR 0002](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0002-the-rules-ship-as-their-own-package.md)
says why.
