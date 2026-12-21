# Eluvion.Pictures

A picture of each run of an [Eluvion](https://github.com/Meerownymous/Eluvion) use case, written by the test that runs it. The tool [Eluvion.Pictures.Tool](https://www.nuget.org/packages/Eluvion.Pictures.Tool) runs the tests and draws their pictures as pages.

We add it to the test project:

```bash
dotnet add package Eluvion.Pictures
```

## A test names its run

As a developer, I want to see which outcome of a use case still lacks a test.

`.Pictured(…)` on a use case, of the namespace `Eluvion.Pictures`, watches its run and names the picture. The rest of the test stays as it was:

```csharp
await new OrderPlacement(
    new RamOrders(),
    new TeaStock(),
    new IgnoredFailures()
).Pictured("Refuses more pieces than the stock has")
    .Yield(new("Tea", 6))
```

The picture goes into the folder that the variable `ELUVION_PICTURES` names; where it is not set, the test writes nothing. `.Pictured(…)` is short for `.Watched(new PictureRecording(…))`, and a test that wants the passages themselves hands `Watched` a `ListRecording`.

[A test pictures every outcome](https://github.com/Meerownymous/Eluvion/blob/main/README.md#a-test-pictures-every-outcome) shows the pages for a small shop. [ADR 0006](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0006-a-watched-run-decorates-the-seed-of-its-chain.md) says how a watched run reaches its steps: the watch decorates the seed of the chain.
