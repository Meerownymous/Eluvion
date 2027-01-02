# ELV30_NestedChain: No branching in a branching, no chain in a step

| Tolerant | Harsh |
| --- | --- |
| warning | error |

You read a flat chain from top to bottom. If a branching contains another one, or a step contains a whole chain, you
have to read from the inside out. [A use case holds one chain](../design-rules.md#a-use-case-holds-one-chain), with one level
of branching at most.

```csharp
// Breaks the rule
seed.Branch(
    () => user.IsAdmin,
    onTrue: new Approved().Branch(
        () => user.IsOwner,
        onTrue: new Pinned(),
        onFalse: new Listed()
    ),
    onFalse: new Queued()
)

// Follows it: ApprovedPost is a step of its own in Steps/
seed.Branch(
    () => user.IsAdmin,
    onTrue: new ApprovedPost(user),
    onFalse: new Queued()
)
```

The same goes for a chain in the lambda of a step:

```csharp
// Breaks the rule
seed.Craft(wish =>
    wish.AsSeed()
        .Craft(new WishAsOrder())
        .Effect(new InOrders(orders))
        .Yield()
)

// Follows it
seed
    .Craft(new WishAsOrder())
    .Effect(new InOrders(orders))
```

## What it reports

| Inner part | Where |
| --- | --- |
| a branching | in the arguments of another branching, also inside a lambda |
| a chain of a seed, a flow or a section | in the lambda of a craft, an effect or a trigger |

These calls and classes of Eluvion are branchings:

| Kind | Names |
| --- | --- |
| Two paths | `Branch`, `BranchAsCraft`, `BranchAsEffect`, `BranchAsTrigger`, `AtLeast` |
| Several cases | `Switch`, `CraftSwitch`, `SeedSwitch`, `Cases`, `VerifiedAgainst`, `Answered` |
| One path or none | `ConditionalCraft`, `ConditionalSeed`, `Spread`, `Matching` |
| Another path after a failure or a refusal | `CraftOrElse`, `CraftOrFallback` |

With several levels, the rule only reports the outermost inner part.

## What passes

| Code | Why |
| --- | --- |
| branchings in a row: `.Spread().Matching(…).Branch(…)` | the chain stays flat |
| a few steps in a row as one path: `onTrue: new Approved().Effect(new InRepo(repo))` | no step of the path branches |
| a `ConditionalCraft` or a `ConditionalSeed` as a case of a switch or of `.VerifiedAgainst(…)` | it is a part of that branching |
| a step with a class of its own that branches or contains a chain | the use case only shows its name |

If an `if`, a `switch` or a `?:` inside the outer part contains the inner call,
[ELV4_BranchedChain](ELV4_BranchedChain.md) reports the place instead.

## What the rule can't see

A branching that a variable or a method passes on. The rule doesn't count the steps of a path either. A review decides
when a path is long enough to become a step of its own.
