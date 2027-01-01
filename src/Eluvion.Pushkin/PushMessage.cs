using Eluvion.Effect;
using Pushkin;

namespace Eluvion.Pushkin;

/// <summary>Effect that sends a push and gives the answer to another effect.</summary>
public sealed class PushMessage(IMessaging messaging, IEffect<AnsweredPush> onAnswer)
    : EffectEnvelope<AddressedPush>(async (push, cancel) =>
    {
        var answer = await messaging.Send(push, cancel);
        await onAnswer.Act(new AnsweredPush(push, answer), cancel);
    });
