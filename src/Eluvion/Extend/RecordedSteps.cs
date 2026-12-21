namespace Eluvion.Extend;

/// <summary>An extending that gives back every step recorded, so that the given recording keeps a passage for each deed of it.</summary>
public sealed class RecordedSteps(IRecording recording) : IExtending
{
    public ICraft<TIn, TOut> Extended<TIn, TOut>(ICraft<TIn, TOut> craft) =>
        new RecordedCraft<TIn, TOut>(craft, recording);

    public IEffect<T> Extended<T>(IEffect<T> effect) =>
        new RecordedEffect<T>(effect, recording);

    public ITrigger Extended(ITrigger trigger) =>
        new RecordedTrigger(trigger, recording);

    public IFlow<T> Extended<T>(IFlow<T> flow) =>
        new RecordedFlow<T>(flow, recording);
}
