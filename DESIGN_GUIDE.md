# Eluvion Use Case Design – Compact LLM Guide

## Core Model

A use case is a **linear chain of objects**.

Seed → Craft → Craft → Effect → Trigger → Yield

All logic is expressed via **data transformation + cardinality**.

---

## Step Semantics

### Craft

Pure transformation or selection.

- Transform: T → T'
- Select: T → 0..1 T
- Expand: T → 0..n T'

---

### Effect

T → T

- acts on the world outside (DB, cache)
- does NOT change the value the chain carries
- must describe resulting state

Example:
.Effect(new InRepo<Post>(repo))

---

### Trigger

T → T

- external reactions (events, notifications)
- no data change

Example:
.Trigger(PublishedPostCreated)

---

### Seed

() → T

Entry into the chain.

---

## Cardinality = Logic

A use case is always a chain of objects, and how many objects there are is the logic.
Where procedural code asks a question and branches on the answer, a chain carries the
answer as a count:

- a condition that holds       → one object
- a condition that does not    → no object
- several matches              → several objects

Expand is where a count comes from. The method below is the body of such a step: it
hands back one Post where the user may delete it and none where they may not, and
the chain then runs once per object it got.

    static IEnumerable<Post> DeletableBy(User u, Post p)
    {
        if (p.AuthorId == u.Id || u.IsAdmin)
            yield return p;
    }

The `if` sits inside the step, where the language is the language (see Design Rules).

Select is the other direction: one object in, nought or one out. `Matching` is that step on a
flow — it narrows the flow to the values a fact holds for, so the facts that validate a value
also select it (see Validation):

    seed.Spread().Matching(new DeletableBy(user))

The same statement reads either way: as the Expand above, where the step itself yields nought
or one Post, and as a fact the flow is narrowed by. Prefer the fact where the statement is one
a chain also validates against, and the Expand where the step builds what it hands on.

The count carries the decision and nothing asks whether anything was found. The fact is asked
per value at yield time, and it travels as a function or as an object of its own.

Cardinality lives in the type:

- ISeed<T>       → exactly one value
- IFlow<T>       → 0..n values, the chain runs once per value
- IOptional<T>   → 0..1 value (Tonga's)

Crossing between them is explicit:

- Spread     : ISeed<IEnumerable<T>> → IFlow<T>
- FirstOf    : IFlow<T> → ISeed<IOptional<T>>
- LastOf     : IFlow<T> → ISeed<IOptional<T>>
- Drained    : IFlow<T> → ISeed<IEnumerable<T>>

An empty flow is a normal outcome: nothing matched, so nothing runs. Where a use
case has to react to that, the reaction is another step in the chain — one that
breaks the run, or yields something else — not a question asked about the flow.

`AtLeast` is that step where the reaction hangs on how many there are. It takes the
bound and both reactions, so no chain can carry only one of them:

    .Drained()
    .AtLeast(1, onMet: new Stored(repo), onShort: new NothingFound(log))

It is an Effect: the values travel on unchanged, and the counting happens at yield.
Breaking the run is one reaction a caller may pick for the short case — the library
does not decide that an empty or short flow is an error.

---

## Control Flow

The shape of a chain is not decided by the language around it. Where a use case
branches, the branch is a step.

Incorrect:
    if (user.Id == post.AuthorId)
        seed.Effect(new Deleted(repo));
    else
        seed.Effect(new Refused(log));

Correct:
    seed.Branch(() => user.Id == post.AuthorId,
        onTrue: new Deleted(repo),
        onFalse: new Refused(log))

Both paths are parameters of the branching step, not calls that may be left off. The
compiler then asks for the other one, so no chain can quietly lack it, and the step
keeps the primitive it stands in for: `EffectBranch` picks a reaction and the value
travels on unchanged, `CraftBranch` picks between two crafts that deliver the same
type, `TriggerBranch` picks between two triggers. Where the two paths deliver types of
their own, the result is a union and `Cases` acts on it.

`.Branch(…)` takes either pair wherever a step chains — on a seed, a craft, a flow, an
effect and a trigger — and what it hands back follows the pair it was given: two crafts
carry the chain on to the crafted type, two effects or two triggers leave the value
where it was.

A branch is strictly two-way. Where there are more cases than two, or where the origin
itself differs, that is `SeedSwitch`, which takes the first case whose condition holds.
Where the cases rest on the value the chain carries, that is `CraftSwitch` — `.Switch(…)`
on a seed or a craft — which asks its cases of the value in their order and takes an
`otherwise` craft as a parameter, so no switch lacks it. A case is a Select, `T → 0..1`: an
`AsCase` or a class wearing `CaseEnvelope`, named after the situation it answers. Where the
cases are refusals ahead of the rest of the chain, the chain says so: `.VerifiedAgainst(refusals…)`
wherever it stands, the steps flat after it, and `.Settled()` to finish — which a seed envelope
does itself where the section is handed to it, and `.Answered(…)` with one answer for each case of
a `OneOf` outcome does on its way. A refusal there is a
craft case, which sees the value and may take its time to ask the memory about it, or a seed case onto `0..1` — `Eluvion.Seed.AsCase` or a class
wearing its `CaseEnvelope` — which asks the wish or the memory it was built with. A step behind
the refusals may turn out otherwise on its own, such as a write that another run beat. It makes its
value or its other case, and `.CraftOrElse(craft, answer)` puts the answer for that other case into
the outcome.

The condition travels as a condition, not as the answer it had while the chain was
written: a branch asks it at every yield, as `SeedSwitch` asks its cases, so a chain
built from a changing condition follows the change (see Smarts).

`if`, `bool` and `null` are not what a chain is built from. Inside one step's own
computation they are ordinary language: a comparison handed to a branching step is
how that step learns which way to go.

---

## Null At The Boundary

Every project of the solution turns on nullable reference types and fails to build where a value
might be null. The code holds no null literal, no `??` and no `!`: [STRICT1016](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1016.md),
[STRICT1023](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1023.md) and
[STRICT1024](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1024.md) say why.

A third party makes no such promise. `ArrivedScalar<T>` is the one class in `src/Eluvion`
that compares against null, under a pragma for `STRICT1016`. It takes a value from outside,
hands it on when it is there, and throws `NullArrivedException` when it is not:

    new ArrivedScalar<Post>(() => JsonSerializer.Deserialize<Post>(body)).Value()

JSON deserialisation goes through it, because the serialiser returns null for the
JSON literal `null`. Anything else that takes a value from outside routes through
this class rather than looking for null itself.

`src/Eluvion.Rules` stands at a boundary of its own, the first of two other places in `src`
that compare against null. A rule asks the compiler for the type or the symbol behind a piece of syntax, and the compiler
answers with nothing where there is nothing to name — a lambda has no type of its own, `nameof` has no method behind it. Nothing
is an answer there rather than a failure: the rule has no violation to report and
stays silent. `ArrivedScalar<T>` would throw instead, and throwing is the one thing an
analyzer must not do. So each of the three rules turns that answer into none or one symbol in
its method `Bound`, under a pragma for `STRICT1016`.

The pictures are the second, where a label reads what a use case yields as a count:
`new[] { value }.OfType<string>()` holds no text for a null. `Environment`, the visit of Roslyn and the attributes
System.Text.Json reads answer null where nothing is there. Each answer is checked in one statement
under a pragma for `STRICT1016`, with a comment naming the API, as Home asks.

The tool marks an absence in its own data with a value: a ring without a doc holds an empty `Doc`,
and one without a reversal an empty text. What the tool needs from outside, such as a resource or a
process, comes through `ArrivedScalar<T>`, and its absence stops the tool.

One line in the pictures asks an object for its type, and
[STRICT1022](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1022.md) is switched off around it alone.
A step, a use case and an exception reach a picture as an object: a step hands itself on as
`this`, so the class behind it is known only to the object. `ClassLabel` calls `GetType()` for the
name of that class, writes the name down and decides nothing by it. A step that names itself
through an interface of its own would implement two, against
[STRICT1002](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1002.md), and its text is no name: a step
may write itself as anything.

---

## Watching A Run

A run is seen from the outside. `Watched<T>` wraps a seed and hands a watch a `Passage` for every
deed a step does while the seed yields: a craft took and yielded, an effect acted, a trigger fired,
a flow spawned, a step threw.

    await new Watched<Post>(postCreation, new AsEffect<Passage>(passages.Add)).Yield();

The envelopes note the passages, so every step that wears one is seen, and a chain is written
without any of this. The watch reaches the envelopes through `Watching`, the one ambient state of
the library; [ADR 0003](docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md) says why.
An unwatched run finds no watch, and `Watching` asks for one with `is { }`.

The links of a seed, a craft, an effect and a trigger hand no passage to the watch. We do not want
a watch to note a link as a step of its own if the link only joins two steps. So a link implements
its interface itself and wears no envelope.
[STRICT1020](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1020.md) reports
five of them and is switched off in their files: `CraftLink`, `Effected`, `Triggered`, `Unchanged`
and `TriggerLink`.

---

## Naming

The general rules for names stand in the Home repo's `docs/naming.md`. The rules below are
Eluvion's own, and they hold here where the two differ.

A name states the result of a step.

Correct:
- NeedingEvaluation
- MatchingEntry
- SanitizedHtml
- WithMentions
- RelevantPosts
- PagedPosts

Incorrect:
- NeedsEvaluation
- StorePost
- HandleX

A seed, a craft, an effect, a trigger and a flow are named this way, and a fact for what holds. A
fact may begin with `Is`, as `IsPayable` does. Every other class carries the noun of its interface:
`ArrivedScalar` is an `IScalar`, and `GatheredReversible` an `IReversible`.

A family of steps keeps its noun, for the word of each family stands over several interfaces:

- Link: `CraftLink`, `SeedLink`
- Branch: `CraftBranch`, `EffectBranch`
- Switch: `CraftSwitch`, `SeedSwitch`
- Morph: `CraftMorph`, `TriggerMorph`
- Crafted…: `CraftedSeed`, `CraftedFlow`
- AsX: `AsCraft`, `AsSeed`
- XEnvelope: `CraftEnvelope`, `FactEnvelope`

A name that ends in -er or -or names an activity, and Eluvion turns it down. Home turns down only
`Handler`, `Producer`, `Factory`, `Manager`, `Service` and `Helper`.

A class that implements an interface of .NET carries its noun, -er included: the private
`ChannelObserver` of `Observed` is an `IObserver<T>`. Home's `docs/naming.md` and
[STRICT4001](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4001.md) give
every class the noun of its interface, so a reader who meets that noun knows the members.

- WithX → enriched object
- AsX → transformation
- Xing → resulting set
- InX → state after effect

Home names a decorator with a verb in -ing. In Eluvion, `Xing` names the resulting set.

---

## Validation

A fact is a statement about a value, asked rather than stored. `IFact<T>` declares the two
things a fact answers: whether it holds for a value, and what to call it in the message
where it does not.

Validation is a step of the library, not something each caller writes again. `Validated<T>`
asks the facts in the order it was handed them and breaks the run at the first one that does
not hold:

    .Effect(new Validated<CreatePostCommand>(
        new AsFact<CreatePostCommand>(cmd => cmd.Title.Length > 0, "title given"),
        titleWithinLimit
    ))

    .Effect(new Validated<int>(number => number > 0, number => number < 100))

A fact travels as a function or as an object of its own, and neither needs a cast at the call
site: there is a constructor for each, because no implicit conversion reaches a bare lambda
or an interface.

The description is optional and comes second. A fact of its own passes its own class name —
`nameof(TitleWithinLimit)`, a compile-time constant that
[STRICT1022](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1022.md) lets
pass — and a bare function describes itself as `AsFact`.

It is an Effect: where every fact holds, the value travels on unchanged. Where one does not,
the break is a `UnfulfilledFactException` (ELV19) and its message names the fact — its description
where it has one, its class name otherwise.

The same facts serve selection, because both ask the one interface: `Matching` narrows a flow
to the values a fact holds for (see Cardinality = Logic).

No attribute takes part in this. Nothing in the library reads attributes.

---

## Layering

HTTP → UseCase → Domain

Explicit mapping:

.Craft(AsCommand)

---

## Example: Create Post

var post = await new FromJson<CreatePostRequest>(body)
    .Craft(AsCreatePostCommand)
    .Effect(new Validated<CreatePostCommand>(titleGiven, titleWithinLimit))
    .Craft(WithAuthor)
    .Craft(AsPost)
    .Effect(new InRepo<Post>(repo))
    .Effect(new InSearchIndex(index))
    .Trigger(PublishedPostCreated)
    .Trigger(NotifiedFollowers)
    .Yield();

---

## Mental Model

Not algorithms.

A chain of objects representing facts.

---

## Design Rules

There are three kinds of rule here, and which kind a rule is decides where it
reaches. Reading a composition rule as a language ban is the most common way to
get this library wrong.

The general C# rules stand in the maintainer's private Home repo, and
[Strictify](https://github.com/Meerownymous/Strictify/tree/main/docs/rules) holds a build to them.
This guide names only what Eluvion adds to them or does differently, each rule under an ELV id.
Enforced By The Build explains the three that an analyzer holds.

### Composing a use case

How a chain comes about. These say nothing about what happens inside one step.

- **ELV1** No bool in a chain's value — a chain carries objects, never a yes or
  no: no ISeed<bool>, no ICraft<T, bool>
- **ELV2** No null travels a chain
- **ELV3** No hidden logic
- **ELV4** No control flow — the chain's shape is not decided by the language
  around it
- **ELV5** Steps are only:
  - Transform
  - Select
  - Expand
  - Effect
  - Trigger

### Building an object

How a class looks. Inside its own methods the language is the language: an `if`, a
`bool`, a loop are ordinary there, and none of these rules reach into them.

- **ELV6** Naming = result
- **ELV8** Never name a class by an interface or a namespace alone
- **ELV10** A class with behaviour implements an interface, one of the library's first
- **ELV13** Nothing changes after it is built
- **ELV14** Smarts only wrap
- **ELV19** An exception type carries the `Exception` suffix

Eluvion adds these points to them:

- **ELV8** A class never takes the bare name of an interface or of a namespace: `Reversible : IReversible`
  is turned down. A step and a fact name the intent alone, as `Effected : ICraft` and `Drained : ISeed`
  do, and leave out the noun that
  [STRICT4001](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4001.md) asks of
  every other class (see Naming).
- **ELV10** A new step looks for one of the library's interfaces first: `ISeed`, `ICraft`, `IEffect`,
  `ITrigger`, `IFlow`, `IReversible`, `ISection`, `IFact`. A reversal bound to its value needs no input any
  more, so it is an `ITrigger`.
- **ELV13** A reversible section carries how far it got in the value it passes on:
  `IReachedValue<T>`, the value with the way back from it. Its steps share no ledger.

### The rules of Strictify

These hold everywhere, inside a method as much as in a chain. Each page gives the reason and an
example.

| What it is about | Rules |
| --- | --- |
| Interfaces and the classes behind them | [STRICT1002](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1002.md), [STRICT1003](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1003.md), [STRICT1004](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1004.md), [STRICT1005](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1005.md), [STRICT1006](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1006.md), [STRICT1010](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1010.md), [STRICT1013](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1013.md), [STRICT1020](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1020.md) |
| Public or private only, static code, static fields | [STRICT1007](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1007.md), [STRICT1001](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1001.md), [STRICT1012](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1012.md) |
| Records and empty types | [STRICT1008](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1008.md), [STRICT1009](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1009.md), [STRICT1011](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1011.md) |
| Null, `??` and `!` | [STRICT1016](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1016.md), [STRICT1023](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1023.md), [STRICT1024](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1024.md) |
| Types settled at compile time | [STRICT1017](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1017.md), [STRICT1018](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1018.md), [STRICT1019](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1019.md), [STRICT1021](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1021.md), [STRICT1022](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1022.md) |
| Doc comments | [STRICT1014](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1014.md), [STRICT1015](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1015.md), [STRICT4003](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4003.md), [STRICT4008](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4008.md) |
| Layout | [STRICT2001](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT2001.md), [STRICT2002](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT2002.md), [STRICT2003](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT2003.md), [STRICT2004](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT2004.md), [STRICT2005](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT2005.md), [STRICT2006](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT2006.md) |
| One return, no needless local | [STRICT3001](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT3001.md), [STRICT3002](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT3002.md) |
| Names | [STRICT4001](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4001.md), [STRICT4002](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4002.md), [STRICT4004](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4004.md), [STRICT4005](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4005.md), [STRICT4006](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4006.md), [STRICT4007](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4007.md), [STRICT4009](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4009.md) |
| Tests | [STRICT5001](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT5001.md), [STRICT5002](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT5002.md) |

Every project of the solution references `Strictify.Harsh`, which fails its build at a breach, save
for the few rules that only warn.

Eluvion departs from them in these places. The options stand in `.editorconfig`, and a pragma stands
beside its line:

| Where | What is different | Why |
| --- | --- | --- |
| `STRICT4001` | The six interfaces of steps and facts need no noun. | A step is named for its result, a fact for what holds. |
| `STRICT4006` | `Craft`, `Effect` and `Trigger` may echo what they are handed. | They are the words of the chain. |
| `STRICT4008` | The seven interfaces of a chain may carry longer remarks. | The remarks teach how to design a step. |
| `Watching` | `STRICT1001`, `STRICT1010` and `STRICT1012` are off. | [ADR 0003](docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md) |
| `Watching` | Five `is { }` ask the `AsyncLocal` for the watch, a comparison with null, unmarked. | [ADR 0003](docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md): an unwatched run has no watch. |
| `Boxed` in `Watching` | One `is { }` compares a yielded value with null, unmarked. | The compiler holds a value of an open `T` possibly null. |
| `Stretch` in `Watching` | `STRICT1003` is off around the class. | A `using` ends a watched stretch, so it is an `IDisposable` alone. |
| The five links under Watching A Run | `STRICT1020` is off. | [ADR 0003](docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md) |
| `ArrivedScalar` | `STRICT1016` is off around one comparison. | Null At The Boundary |
| `ClassLabel` of the pictures | `STRICT1022` is off around one call. | Null At The Boundary |
| `Pictured` and its private `Unwatched` | `STRICT1003` is off around each class. | [ADR 0003](docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md): a test sees its run through the watch of `Watching`, and a `using` ends the stretch that watch covers. |
| `PicturesFolderScalar`, `NodeAnswer` and `PageJson` of the pictures | `STRICT1016` is off around one comparison each. | Home's rule for null at the border of a third-party API: Null At The Boundary |
| `StandInBranch` of the examples | `STRICT1016` is off around one comparison. | Home's rule for null at the border of a third-party API: Apia's `IBranch` hands over an entity of an open `T`. |
| `Bound` in each rule of `src/Eluvion.Rules` | `STRICT1016` is off around one comparison. | Null At The Boundary |

### Enforced By The Build

Some of these rules are an analyzer rather than prose, so breaking one stops the build and
cannot be read past. `src/Eluvion.Rules` holds them, and `.editorconfig` raises each id to
`error`. The diagnostic states the correction and carries its `ELV` id, so the reasoning
behind it is found here.

The same rules are published as **`Eluvion.Rules`**, for the projects that write use cases —
that is where the hurdle is wanted, and an agent routes around prose wherever it reads it.
Installing `Eluvion` carries none of them: opting in is a sentence of its own, and raising an
id to `error` is another. See [ADR 0002](docs/adr/0002-the-rules-ship-as-their-own-package.md).

Enforced here, over `src/Eluvion`, `src/Eluvion.Pictures`, `src/Eluvion.Pictures.Tool`, the
examples, and the tests of each:

- **ELV1** — `bool` as a type argument of one of the library's own interfaces: `ISeed<bool>`,
  `ICraft<T, bool>`, a step whose envelope names `bool` as the value it yields, and a step built
  in place on one. The question is put to the compiler and never to how a name is spelled, so a
  `bool` inside a step's own method and a `Func<bool>` handed to `CraftBranch` are a different
  matter and stay. So does an `IFact<bool>`: a fact is asked about a value rather than carrying
  one, and a chain that does carry a bool is reported at the interface carrying it.
- **ELV4** — an `if`, a `switch` or a `?:` holding a call that yields a chain, as `seed.Craft(...)`
  and `flow.Matching(...)` do. The rule reports too little rather than too much, and both of its
  gaps are deliberate. A branch that picks a step and hands it on passes, because that is how a
  branching step is built: `CraftBranch`, `EffectBranch` and `TriggerBranch` each end in
  `(condition() ? onTrue : onFalse)`, so a rule reading a picked step as a chain would flag the
  very pattern this one asks for. A step or a chain built with `new` inside a branch passes for
  the same reason — constructing a step to hand on and constructing a chain look alike — and
  following the step a branch puts in a variable would need dataflow across statements on top. A
  false alarm on correct code teaches the suppression reflex, which nothing takes away again, so
  what is flagged is the one shape with no defence: the chain assembled inside the branch itself.
  The library builds no chains, so this rule only ever speaks in the code that writes use cases.
- **ELV14** — a smart that runs something while the chain is written: inside an extension
  method on one of the library's interfaces, or one answering with one, a call that yields, acts,
  fires or asks what it is called on — `Yield`, `Act`, `Fire`, `Holds`, and `Value` on a scalar —
  and every `await`. What a lambda, an anonymous method or a local function in the smart does
  runs with the chain and is not touched, and neither is a method that is no smart.

That the analyzer ran at all is checked too, because the way it stops working is silent:
a `Microsoft.CodeAnalysis.CSharp` above the compiler in the SDK runs no analysis, reports
nothing and leaves the build green. `tests/Eluvion.Canary` breaks every enforced rule on
purpose and is expected not to compile, so a green build there is the alarm:

    dotnet build tests/Eluvion.Canary/Eluvion.Canary.csproj    # must fail, with ELV1, ELV4 and ELV14

It is deliberately outside `Eluvion.sln`. CI builds it on its own and fails where it compiles
or where an expected id is missing. A rule the analyzer gains gets a method in the canary and
its id in that step's list.

`src/Eluvion.Rules` itself is the one place in `src` the rules are not checked by the
compiler, because a project cannot analyze itself; there they hold by hand.

---

## Doc Comments

The interfaces carry the rules, because an agent that consumes the package sees them
and nothing else.

Each primitive interface gets:

- **`<summary>`** — what the thing *is*, in one sentence. Present tense, no activity verbs.
- **`<remarks>`** — how to name an implementation, with one or two real examples, and the mistake
  this primitive invites. They are short and stand without a link.

Example:

    /// <summary>A step that acts on the world outside and lets the value travel on unchanged.</summary>
    /// <remarks>
    /// Name it for the state it reaches: <c>InRepo</c>, <c>ReservedStock</c>. A write that makes a new value, such as an id, is
    /// an <see cref="ICraft{TIn,TOut}"/>. A check that fails throws.
    /// </remarks>

Every public type carries a doc comment of one sentence, a delegating one too:
[STRICT1014](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1014.md) and [STRICT4008](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4008.md).
A member that implements an interface is documented there, so CS1591 is suppressed in the csproj.

---

## Smarts

Home's `docs/csharp-design.md` holds this rule under Smarts wrap, and ELV14 enforces it.

Calling a chaining method is still wrapping. Every Trigger, Effect and Craft
in this library builds a link and returns it, so a smart that calls one has
built an object and nothing more:

Correct:
    public static ICraft<TInput, TCrafted> Trigger<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Action trigger
    ) => origin.Trigger(new AsTrigger(trigger));

Incorrect:
    public static ISeed<T> AsSeed<T>(this IScalar<T> scalar) =>
        new AsSeed<T>(scalar.Value());

The incorrect one reads the value while the chain is written. The correct one
hands the scalar on and lets AsSeed ask for the value at yield time.

One smart is excepted, and `ELV14` is switched off around it alone: `.Yield(…)`
with one answer for each case of a `OneOf` outcome. It is `.Answered(…).Yield()`
said at once, for the edge that turns an outcome into its reply — a route, a
consumer — where the chain is written and run in one statement anyway. The answer
itself is a step, `Answered`, so a chain that is handed on rather than run says
`.Answered(…)` and leaves the yield to whoever holds it.

---

## Tests

A test class holds tests alone, and a test asserts once:
[STRICT5001](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT5001.md) and [STRICT5002](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT5002.md).
What several tests need is a class of its own, beside the examples.

---

## Summary

A use case is a chain of objects where logic is expressed through transformation and cardinality, not control flow.
