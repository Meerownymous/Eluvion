# Eluvion

With Eluvion, you write a use case as objects. The words below name the parts
of a use case. The API, the documentation and the design rules all use them.

## Language

**Step**:
One object in a **Chain** that does one piece of the use case.
_Avoid_: handler, stage, middleware, operation

**Use case**:
A class that contains one **Chain** and starts no other. The **Chain** begins with the **Seed** of the wish that you
pass to `Yield(wish)`. The constructor takes what the use case needs.
_Avoid_: handler, service, interactor

**Chain**:
The **Steps** of one use case, in the order they run.
_Avoid_: pipeline, flow, workflow

**Seed**:
The start of a **Chain**, with exactly one value.
_Avoid_: source, provider, factory

**Craft**:
A **Step** that turns the value into another one. The logic of the use case is in its **Crafts**.
_Avoid_: mapper, transformer, converter

**Effect**:
A **Step** that changes the outside world and passes the value on unchanged.
_Avoid_: side effect, command, writer

**Trigger**:
A **Step** that acts without looking at the value.
_Avoid_: notifier, publisher, hook

**Flow**:
The start of a **Chain** with zero, one or many values. The whole **Chain** runs once per value.
_Avoid_: stream, sequence, enumerable

**Fact**:
A statement about the world that is true or false. It is asked each time and never stored. If the
statement is about the value in a **Chain**, it is an `IFact`. An `IFact` says whether it is true for
that value, and what to call it if it isn't. `Validated` asks the facts about a value in order
and stops the run at the first one that is false.
_Avoid_: predicate, flag, boolean

**Select**:
A **Step** that takes one value and passes on zero or one, so the count is the decision.
On a **Flow**, that **Step** is `Matching`. It only passes on the values for which a **Fact** is true,
so you can use the same **Facts** to validate and to select. An empty
result is a normal outcome. If the use case reacts to it, that is a later **Step**.
_Avoid_: filter, where, query

**Branch**:
A **Step** that takes a condition and both paths, so you can't forget one of them.
The condition is a **Fact** that the **Step** asks at every yield. The **Chain**
stays linear, whichever path runs. There is one for each primitive: BranchAsCraft, BranchAsEffect,
BranchAsTrigger.
_Avoid_: fork, ternary, conditional, if/else

**Gate**:
A **Step** that checks how many values a **Chain** has. It takes a bound and both reactions,
so you can't forget one of them. At every yield, it counts the values and runs the reaction for
"met" or for "short". The values go on unchanged. `AtLeast` checks a minimum.
_Avoid_: guard, check, ensure, require, assert

**Reversible**:
A section of a **Chain** where an **Effect** may have a **Reversal**. If a **Step** in it fails or the run is cancelled,
the **Reversals** run in reverse order. They start with the **Reversal** of the **Step** where the section stopped and go
back to the start of the section.
_Avoid_: transaction, saga, unit of work, atomic

**Reversal**:
The **Effect** that takes back what another **Effect** did, inside a **Reversible** section.
_Avoid_: undo, rollback, compensation, revert

**Failure bucket**:
The **Effect** that receives each **Reversal** that failed in a **Reversible** section, so the remaining ones still run.
_Avoid_: failure handler, error sink, failures

**Opening**:
A part of a **Chain** that a **Seed**, a section or a **Flow** opens, such as a verified or a reversible
section. Each of its **Steps** goes through the **Extending** of the **Chain** it opens on.
_Avoid_: builder, factory

**Extending**:
What a use case does to each **Step** before it adds the **Step** to its **Chain**. `Extended(extending)`
wraps the use case. The extended **Seed** of its **Chain** then sends each **Step** through the extending.
`Unextending` leaves each **Step** as it is.
_Avoid_: middleware, interceptor, plugin

**Recorded steps**:
The **Extending** that records each **Step**: an `IRecording` keeps a **Passage** for everything the **Step** does.
The `IRecording` is no **Effect**.
_Avoid_: watch, listener, observer, tracer, sink, log

**Passage**:
One thing that one **Step** did in a recorded run, with the value it did it with.
_Avoid_: event, trace, record

**Picture**:
The list of **Passages** from one run of a use case, with its title and what came out. `PictureRecording` writes it for
`eluvion-pictures`.
_Avoid_: snapshot
