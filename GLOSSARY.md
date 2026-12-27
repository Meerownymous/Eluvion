# Eluvion

A use case expressed as objects rather than as a procedure. The language below
names the parts a use case is built from, and is the vocabulary the API, the
documentation and the design rules all use.

## Language

**Step**:
One object in a **Chain**, carrying one piece of the use case.
_Avoid_: handler, stage, middleware, operation

**Use case**:
A class that holds one **Chain** and starts no other, begun by the **Seed** of the wish that
`Yield(wish)` hands it. Its constructor takes what the use case needs.
_Avoid_: handler, service, interactor

**Chain**:
The ordered composition of **Steps** that expresses one use case.
_Avoid_: pipeline, flow, workflow

**Seed**:
The origin of a **Chain**, holding exactly one value.
_Avoid_: source, provider, factory

**Craft**:
A **Step** that turns the value into another one. It carries the use case's logic.
_Avoid_: mapper, transformer, converter

**Effect**:
A **Step** that acts on the world outside and lets the value travel on unchanged.
_Avoid_: side effect, command, writer

**Trigger**:
A **Step** that acts without regard to the value.
_Avoid_: notifier, publisher, hook

**Flow**:
An origin of nought to many values, where the whole **Chain** runs once per value.
_Avoid_: stream, sequence, enumerable

**Fact**:
A statement about the world that holds or does not, asked rather than stored. Where the
statement is about the value a **Chain** carries, `IFact` declares it: whether it holds for
that value, and what to call it where it does not. `Validated` asks a value's facts in order
and breaks the run at the first that does not hold.
_Avoid_: predicate, flag, boolean

**Select**:
A **Step** that lets nought or one value on where one came in, so that the count carries the
decision. `Matching` is that **Step** on a **Flow**: it narrows the **Flow** to the values a
**Fact** holds for, which is why the same **Facts** serve validation and selection. An empty
result is a normal outcome, and reacting to it is a later **Step**.
_Avoid_: filter, where, query

**Branch**:
A **Step** that takes a condition and both of its two paths, so that a **Chain** cannot
lack one. The condition is a **Fact** the **Step** asks at every yield, and the **Chain**
stays linear whichever path ran. There is one per primitive: BranchAsCraft, BranchAsEffect,
BranchAsTrigger.
_Avoid_: fork, ternary, conditional, if/else

**Gate**:
A **Step** that takes a bound on how many values a **Chain** carries and both reactions to it,
so that a **Chain** cannot lack one. It counts the values at every yield and acts through the
met or the short reaction; the values travel on unchanged. `AtLeast` holds a minimum.
_Avoid_: guard, check, ensure, require, assert

**Reversible**:
A section of a **Chain** where an **Effect** may carry a **Reversal**; when a **Step** in it fails,
the **Reversals** from the start of the section up to and including that **Step** run in reverse order.
_Avoid_: transaction, saga, unit of work, atomic

**Reversal**:
The **Effect** that takes back what another **Effect** did, within a **Reversible** section.
_Avoid_: undo, rollback, compensation, revert

**Failure bucket**:
The **Effect** that a **Reversible** section hands each **Reversal** that failed, so that the way back goes on.
_Avoid_: failure handler, error sink, failures

**Opening**:
A part of a **Chain** that a **Seed**, a section or a **Flow** opens, such as a verified or a reversible
section. It hands each of its **Steps** through the **Extending** of the **Chain** it opens on.
_Avoid_: builder, factory

**Extending**:
What a use case does to each **Step** of its **Chain** before the **Step** joins it: `Extended(extending)`
wraps the use case, and the extended **Seed** of its **Chain** hands each **Step** through the extending.
`Unextending` leaves each **Step** as it is.
_Avoid_: middleware, interceptor, plugin

**Recorded steps**:
The **Extending** that gives back each **Step** recorded, so that an `IRecording` keeps a **Passage** for every deed of it.
The `IRecording` is no **Effect**.
_Avoid_: watch, listener, observer, tracer, sink, log

**Passage**:
One deed of one **Step** in a recorded run, with the value it was done with.
_Avoid_: event, trace, record

**Picture**:
A **Passage** list of one run of a use case, with its title and what came out, as `PictureRecording` writes it for `eluvion-pictures`.
_Avoid_: snapshot
