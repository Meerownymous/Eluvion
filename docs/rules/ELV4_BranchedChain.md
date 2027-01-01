# ELV4_BranchedChain: No control flow decides a chain's shape

| Tolerant | Harsh |
| --- | --- |
| warning | error |

If a chain is built inside a branch, you have to read every path of the method to know the chain. [A branch is a
step](../design-rules.md#a-branch-is-a-step) shows the steps that branch.

```csharp
// Breaks the rule
return draft
    ? seed.Craft(new Drafted())
    : seed.Craft(new Published());
```

## What it reports

An `if`, a `switch` or a `?:` that contains a call that yields a chain, such as `seed.Craft(…)` or
`flow.Matching(…)`.

## What passes

A branch may pick a step and pass it on:

```csharp
ICraft<Post, Post> step = draft ? new Drafted() : new Published();
return seed.Craft(step);
```

`seed.Craft(draft ? new Drafted() : new Published())` passes too, and so does a step or a chain built with `new` inside
the branch. The library writes its own branching steps that way, for example `BranchAsCraft`:

```csharp
(condition() ? onTrue : onFalse).Yield(value)
```

## What the rule can't see

A step that a branch picks and a variable passes on. To follow it, the rule would have to analyze several statements,
and it would report correct code as well.
