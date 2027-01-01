# ELV29_UnusableOption: An option does something

| Tolerant | Harsh |
| --- | --- |
| warning | error |

If you misspell an option in the `.editorconfig`, its rule finds nothing. That looks like code without a mistake, so
nobody notices that the check never ran.

```ini
[*.cs]
# The rule for stored records reads this key.
eluvion.stored_types = Stale
```

[SNIP1034_UnusableOption](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1034_UnusableOption.md) does
the same for the keys of Snippers.

## What the rule reports

| Mistake | Example |
| --- | --- |
| a key that begins with `eluvion.` and that no rule reads | `eluvion.stored_type`, without the last letter |
| a name with brackets, or with a namespace where only the name counts | `Shop.IUseCase`, `EntityBlueprint<>` |
| a namespace with a wildcard | `Shop.Entities.*` |
| other upper and lower case than in the code, for everything but a union | `IUsecase` for `IUseCase` |

You see each mistake once, at the first file that the option belongs to.

## What the rule can't see

One `.editorconfig` often serves a whole solution. A name that is missing in one project may be in another one. So the
rule passes a name that it finds nowhere, such as `Shop.Entites`.

To prove your options, break the rule once: write code that it has to report, build, and remove it again.
