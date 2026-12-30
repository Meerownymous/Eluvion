# Eluvion.Pictures

With this package, your tests write a picture of each run of an [Eluvion](https://github.com/Meerownymous/Eluvion) use case. The tool [Eluvion.Pictures.Tool](https://www.nuget.org/packages/Eluvion.Pictures.Tool) runs the tests and turns their pictures into pages.

We add it to the test project:

```bash
dotnet add package Eluvion.Pictures
```

## A test names its run

As a developer, I want to see which outcome of a use case still has no test.

Call `.Pictured(…)` on a use case to record its run and name the picture. It is in the namespace `Eluvion.Pictures`. The rest of the test stays the same:

```csharp
await new OrderPlacement(
    new RamOrders(),
    new TeaStock(),
    new IgnoredFailures()
).Pictured("Refuses more pieces than the stock has")
    .Yield(new("Tea", 6))
```

The environment variable `ELUVION_PICTURES` says which folder the pictures go into, and without it no picture is written. `.Pictured(title)` is short for `.Pictured(new PictureRecording(title))`. If a test needs the passages themselves, pass a `ListRecording` instead.

[A test pictures every outcome](https://github.com/Meerownymous/Eluvion/blob/main/README.md#a-test-pictures-every-outcome) shows the pages for a small shop, and [ADR 0006](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0006-an-extending-decorates-the-seed-of-a-chain.md) says how a recorded run reaches its steps: an extending decorates the seed of the chain.
